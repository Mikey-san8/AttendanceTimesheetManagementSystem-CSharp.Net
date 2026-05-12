namespace ATSM.Client.Models.Table
{
    public class PaginationFilter
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; } 
        public DateTime? ClockInFrom { get; set; }
        public DateTime? ClockInTo { get; set; }
        public DateTime? ClockOutFrom { get; set; }
        public DateTime? ClockOutTo { get; set; }
        public DateTime? BreakStartFrom { get; set; }
        public DateTime? BreakStartTo { get; set; }
        public DateTime? BreakEndFrom { get; set; }
        public DateTime? BreakEndTo { get; set; }
        public decimal? MinDuration { get; set; }
        public decimal? MaxDuration { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
