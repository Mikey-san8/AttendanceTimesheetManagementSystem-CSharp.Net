using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Application.Parameters
{
    public class AttendanceParam : FilterParam
    {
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
