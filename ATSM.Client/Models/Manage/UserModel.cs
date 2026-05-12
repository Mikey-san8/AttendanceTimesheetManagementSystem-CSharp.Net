namespace ATSM.Client.Models.Manage
{
    public class UserModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<string> Roles { get; set; } = [];
        public string CurrentRole { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsSelected { get; set; } = false;
    }
}
