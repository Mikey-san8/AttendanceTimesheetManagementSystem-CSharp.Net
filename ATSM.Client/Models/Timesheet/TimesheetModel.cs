namespace ATSM.Client.Models.Timesheet
{
    public class TimesheetModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string TaskDescription { get; set; } = string.Empty;
        public decimal HoursWorked { get; set; }
        public bool IsApproved { get; set; }
        public string? ApproverName { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }

    public class CreateTimesheetModel
    {
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string ProjectName { get; set; } = string.Empty;
        public string TaskDescription { get; set; } = string.Empty;
        public decimal HoursWorked { get; set; }
    }

    public class UpdateTimesheetModel
    {
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string ProjectName { get; set; } = string.Empty;
        public string TaskDescription { get; set; } = string.Empty;
        public decimal HoursWorked { get; set; }
    }
}
