using Sortech_Assignment.Entities;

namespace Sortech_Assignment.Repositories
{
    public class Repository : IRepository
    {
        public List<string> blockedCountries = new List<string>();
        public List<Log> logs = new List<Log>();
        private readonly List<TempBlock> tempBlocks = new List<TempBlock>();    
        public bool AddBlockedCountry(string country)
        {
            if (blockedCountries.Contains(country))
            {
                return false;
            }
            blockedCountries.Add(country);
            return true;
        }
        public List<string> GetBlockedCountries()
        {
            return blockedCountries;
        }
        public bool RemoveBlockedCountry(string country)
        {
            if (!blockedCountries.Contains(country))
            {
                return false;
            }
            blockedCountries.Remove(country);
            return true;
        }
        public bool LogAttempt(Log log)
        {
            logs.Add(log);
            return true;
        }
        public List<Log> GetLogs()
        {
            return logs;
        }

        public bool TempBlock(TempBlock tempBlock)
        {
            tempBlocks.Add(tempBlock);
            return true;
        }

        public List<TempBlock> GetTempBlocks()
        {
            return tempBlocks;
        }

        public bool RemoveTempBlock(List<TempBlock> block)
        {
            tempBlocks.RemoveAll(b => block.Contains(b));
            return true;
        }
    }
}
