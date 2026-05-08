using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Application.DTOs.Timesheet
{
    public class TimesheetApprovalDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string TaskDescription { get; set; } = string.Empty;
        public decimal HoursWorked { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
