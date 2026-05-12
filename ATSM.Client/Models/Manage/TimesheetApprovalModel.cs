namespace ATSM.Client.Models.Manage
{
    public class TimesheetApprovalModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public string TaskDescription { get; set; } = string.Empty;
        public decimal Duration { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
