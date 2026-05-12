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
        public string TaskName { get; set; } = string.Empty;
        public string TaskDescription { get; set; } = string.Empty;
        public decimal Duration { get; set; }
        public int IsApproved { get; set; } = 0;
        public Guid? ApprovedBy { get; set; }
        public virtual ApplicationUser? Approver { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
