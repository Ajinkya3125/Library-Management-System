using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Shared.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public bool IsSuperAdmin { get; set; } = false;
    }
}
