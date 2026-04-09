using Microsoft.AspNetCore.Identity;

namespace PeakFoto.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public string? Bio { get; set; }
        public string? Address { get; set; }
        public string? FacebookUrl { get; set; }
        public bool IsActive { get; set; } = true;

        public decimal BasePrice { get; set; }
        public string? Concepts { get; set; }

    }
}
