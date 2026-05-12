namespace ATSM.Client.Models.Parameters
{
    public class FilterParam
    {
        public DateTime? From { get; set; } = DateTime.Now.AddYears(-1);
        public DateTime? To { get; set; } = DateTime.Now;
        public string? SearchTerm { get; set; }
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 20;
        public string? SortColumn { get; set; }
        public string? SortDirection { get; set; } = "asc";
    }
}
