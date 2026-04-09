using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.Shared.Models
{
    public class UserAccess
    {
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public AppUser AppUser { get; set; }

        public string ModuleName { get; set; }

        public bool CanAccess { get; set; }
    }
}
