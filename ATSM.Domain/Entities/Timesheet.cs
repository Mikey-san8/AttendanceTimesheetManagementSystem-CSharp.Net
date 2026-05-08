using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Domain.Entities
{
    public class Timesheet
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public DateTime Date { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string TaskDescription { get; set; } = string.Empty;
        public decimal HoursWorked { get; set; }
        public bool IsApproved { get; set; } = false;
        public Guid? ApprovedBy { get; set; }
        public virtual ApplicationUser? Approver { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
