namespace Sortech_Assignment.Entities
{
    public class Log
    {
        public string IpAddress { get; set; }
        public DateTime Timestamp { get; set; }
        public string CountryCode { get; set; }
        public bool IsBlocked { get; set; }
        public string UserAgent { get; set; }
        /*
         ▪ IP address
▪ Timestamp
▪ Country code
▪ Blocked status
▪ UserAgent
         */
    }
}
