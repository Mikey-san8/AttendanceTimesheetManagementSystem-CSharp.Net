namespace ATSM.Client.Models.Manage
{
    public class PendingTimesheetModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = "";
        public DateTime Date { get; set; }
        public string ProjectName { get; set; } = "";
        public string TaskDescription { get; set; } = "";
        public decimal HoursWorked { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
