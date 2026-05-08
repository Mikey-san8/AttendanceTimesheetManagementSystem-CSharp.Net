using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Application.DTOs.Admin
{
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<string> Roles { get; set; } = [];
        public string CurrentRole { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
