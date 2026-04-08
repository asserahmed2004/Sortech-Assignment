namespace Sortech_Assignment.Entities
{
    public class TempBlock
    {
        public string Country { get; set; }
        public DateTime BlockedAt { get; set; } = DateTime.Now;
        public int MinutesBlocked { get; set; }
        public DateTime BlockExpiresAt { get;set; }
    }
}
