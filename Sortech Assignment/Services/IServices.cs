using Microsoft.AspNetCore.Mvc;
using Sortech_Assignment.Entities;

namespace Sortech_Assignment.Services
{
    public interface IService
    {
        public Task<bool> AddBlockedCountry(string country);
        public Task<bool> RemoveBlockedCountry(string country);
        public Task<List<string>> GetBlockedCountries(int? pagenumber,int? pagesize, string? search);
        public Task<IpApiResponse> GetIpInfo(string ipAddress);
        public Task<bool> IsCountryBlocked(string country);
        public Task<List<Log>> GetFailedLogs();
        public Task<bool> TempBlock(string country, int durationInMinutes);
        public Task<int> RemoveTempBlock();
        public Task<List<TempBlock>> GetTempBlocks();
    }
}
