using Microsoft.AspNetCore.Identity;

namespace ExportBlazer.Data
{
    // Custom ApplicationUser class extending IdentityUser
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Department { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}