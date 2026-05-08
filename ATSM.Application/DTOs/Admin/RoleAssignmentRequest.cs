using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Application.DTOs.Admin
{
    public class RoleAssignmentRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
