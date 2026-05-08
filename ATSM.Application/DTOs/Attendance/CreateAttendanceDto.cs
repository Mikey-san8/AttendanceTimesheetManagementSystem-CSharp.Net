using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Application.DTOs.Attendance
{
    public class CreateAttendanceDto
    {
        public DateTime Date { get; set; }
        public DateTime? ClockInTime { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public string? Notes { get; set; }
    }
}
