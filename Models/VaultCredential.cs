
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SecurePasswordVault.Models
{
    public class VaultCredential
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string WebsiteName { get; set; } = string.Empty;

        [Required]
        public string WebsiteUrl { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string EncryptedPassword { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // User ownership
        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }
    }
}
