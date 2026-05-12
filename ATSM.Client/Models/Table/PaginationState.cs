namespace ATSM.Client.Models.Table
{
    public class PaginationState
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalCount { get; set; } = 0;

        public string SearchTerm { get; set; } = string.Empty;

        public string SortColumn { get; set; } = string.Empty;
        public string SortDirection { get; set; } = "asc";

        public int Skip => (CurrentPage - 1) * PageSize;
    }
}
