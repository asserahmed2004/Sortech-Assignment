using Sortech_Assignment.Entities;

namespace Sortech_Assignment.Repositories
{
    public interface IRepository
    {
        public bool AddBlockedCountry(string country);
        public bool RemoveBlockedCountry(string country);
        public List<string> GetBlockedCountries();
        public bool LogAttempt(Log log);
        public List<Log> GetLogs();
        public bool TempBlock(TempBlock tempBlock);
        public List<TempBlock> GetTempBlocks();
        public bool RemoveTempBlock(List<TempBlock> block);

    }
}
