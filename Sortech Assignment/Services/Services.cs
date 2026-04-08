
using IpApi;
using IPGeolocation.Api;
using IPGeolocation.Client;
using IPGeolocation.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Quartz;
using Sortech_Assignment.Entities;
using Sortech_Assignment.Repositories;
using System.Net;
using System.Net.Http;
using System.Text.Json;


namespace Sortech_Assignment.Services
{
    public class Service(IRepository repository, IHttpClientFactory httpClientFactory) : IService
    {

        private HttpClient _httpClient = httpClientFactory.CreateClient("Ip");

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true

        };
        public async Task<bool> AddBlockedCountry(string country)
        {
            var result = repository.AddBlockedCountry(country);
            return result;
        }

        public async Task<List<string>> GetBlockedCountries(int? pagenumber, int? pagesize, string? search)
        {
            var result = repository.GetBlockedCountries();
            if (pagenumber.HasValue && pagesize.HasValue)
            {
                result = result.Skip((pagenumber.Value - 1) * pagesize.Value).Take(pagesize.Value).ToList();

            }
            if (!string.IsNullOrEmpty(search))
            {
                result = result.Where(c => c.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            return result;
        }

        public async Task<bool> RemoveBlockedCountry(string country)
        {
            var result = repository.RemoveBlockedCountry(country);
            return result;
        }
        public async Task<IpApiResponse> GetIpInfo(string ipAddress)
        {

            if (!IPAddress.TryParse(ipAddress, out IPAddress address))
            {
                return null;

            }

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://api.ipapi.com/api/{ipAddress}?access_key=3bba7a6ac02e889b82dcfa86b4ce0bc0"),
                Headers =
                {
                    { "Accept", "application/json" },
                },
            };
            using (var response = client.SendAsync(request).Result)
            {
                response.EnsureSuccessStatusCode();
                var body = response.Content.ReadAsStringAsync().Result;
                if (string.IsNullOrEmpty(body))
                {
                    return null;
                }
                var ipInfo = JsonSerializer.Deserialize<IpApiResponse>(body, _jsonOptions);
                return ipInfo;

            }

        }
        public async Task<bool> IsCountryBlocked(string Ip)
        {
            var blockedCountries = repository.GetBlockedCountries();
            var ipInfo = await GetIpInfo(Ip);
            if (ipInfo == null || string.IsNullOrEmpty(ipInfo.CountryCode))
            {
                return false;
            }
            var test = blockedCountries.Contains(ipInfo.CountryCode);
            if (test)
            {
                var log = new Log
                {
                    IpAddress = Ip,
                    CountryCode = ipInfo.CountryCode,
                    Timestamp = DateTime.UtcNow,
                    IsBlocked = true,
                    UserAgent = ""
                };
                repository.LogAttempt(log);
            }
            else
            {
                var log = new Log
                {
                    IpAddress = Ip,
                    CountryCode = ipInfo.CountryCode,
                    Timestamp = DateTime.UtcNow,
                    IsBlocked = false,
                    UserAgent = ""
                };
                repository.LogAttempt(log);
            }
            return test;
        }
        public async Task<List<Log>> GetFailedLogs()
        {
            var logs = repository.GetLogs();
            logs = logs.Where(l => l.IsBlocked).ToList();
            return logs;

        }

        public async Task<bool> TempBlock(string country, int durationInMinutes)
        {
            if (durationInMinutes <= 0 && durationInMinutes > 1440)
            {
                return false;
            }
            var existingBlocks = repository.GetTempBlocks();
            if (existingBlocks.Any(b => b.Country.Equals(country, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }
            var Dto = new TempBlock
            {
                Country = country,
                MinutesBlocked = durationInMinutes,
                BlockExpiresAt = DateTime.Now.AddMinutes(durationInMinutes)

            };
            var result = repository.TempBlock(Dto);
            return result;


        }

        public async Task<int> RemoveTempBlock()
        {

            var Blocks = repository.GetTempBlocks();
            var now = DateTime.Now;
            List<TempBlock> expiredBlocks = Blocks.Where(b => b.BlockExpiresAt <= now).ToList();
            repository.RemoveTempBlock(expiredBlocks);

            return expiredBlocks.Count;


        }
        public async Task<List<TempBlock>> GetTempBlocks()
        {
            var blocks = repository.GetTempBlocks();
            return blocks;
        }

    }
    public class Back(IService service) : IJob
    {
        
        public async Task Execute(IJobExecutionContext context)
        {
            await service.RemoveTempBlock();
        }
    }
}
