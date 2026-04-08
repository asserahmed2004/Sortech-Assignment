using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sortech_Assignment.Services;

namespace Sortech_Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CounteriesController(IService services) : ControllerBase
    {

        [HttpPost("block/{CountryCode}")]
        public async Task<IActionResult> Block(string CountryCode)
        {
            var result = await services.AddBlockedCountry(CountryCode);
            if (!result)
            {
                return BadRequest($"Country {CountryCode} is already blocked.");
            }
            return Ok($"Country {CountryCode} is blocked.");

        }
        [HttpDelete("block/{CountryCode}")]
        public async Task<IActionResult> Unblock(string CountryCode)
        {
            var result = await services.RemoveBlockedCountry(CountryCode);
            if (!result)
            {
                return NotFound($"Country {CountryCode} is not blocked.");
            }
            return Ok($"Country {CountryCode} is unblocked.");
        }
        [HttpGet("block")]
        public async Task<IActionResult> GetBlockedCountries([FromQuery] int? pagenumber, [FromQuery] int? pagesize, [FromQuery] string? search)
        {

            var result = await services.GetBlockedCountries(pagenumber, pagesize, search);

            return Ok(result);
        }
        [HttpGet("ipinfo")]
        public async Task<IActionResult> GetIpInfoEndpoint([FromQuery] string? ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            }

            var ipInfo = await services.GetIpInfo(ipAddress);
            if (ipInfo == null)
            {
                return NotFound($"No information found for IP address {ipAddress}.");
            }
            return Ok(ipInfo);
        }
        [HttpGet("Check")]
        public async Task<IActionResult> IsCountryBlocked([FromQuery] string? ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
            }
            var result = await services.IsCountryBlocked(ipAddress);
            if (result)
            {
                return Ok($"The country associated with IP address {ipAddress} is blocked.");
            }
            else
            {
                return Ok($"The country associated with IP address {ipAddress} is not blocked.");
            }
        }
        [HttpGet("failedlogs")]
        public async Task<IActionResult> GetLogs()
        {
            var logs = await services.GetFailedLogs();
            return Ok(logs);
        }
        [HttpPost("tempblock")]
        public async Task<IActionResult> TempBlock([FromQuery] string CountryCode, [FromQuery] int durationInMinutes)
        {
            var result = await services.TempBlock(CountryCode, durationInMinutes);
            if (!result)
            {
                return BadRequest($"Failed to temporarily block country {CountryCode}.");
            }
            return Ok($"Country {CountryCode} is temporarily blocked for {durationInMinutes} minutes.");
        }
        [HttpDelete("tempblock")]
        public async Task<IActionResult> RemoveTempBlock()
        {
            var result = await services.RemoveTempBlock();
            if (result == 0)
            {
                return NotFound("No temporary blocks found to remove.");
            }
            return Ok($"Removed {result} temporary block(s).");
        }
        [HttpGet("tempblock")]
        public async Task<IActionResult> GetTempBlocks()
        {
            var tempBlocks = await services.GetTempBlocks();
            return Ok(tempBlocks);

        }
    }
}
