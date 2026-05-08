namespace ATSM.Client.Models.Parameters
{
    public class AttendanceParam
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? Search { get; set; }
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 20;
        public string? SortColumn { get; set; }
        public string? SortDirection { get; set; } = "desc";
    }
}
