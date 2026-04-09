using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.Shared.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        public int TypeId { get; set; }

        [ForeignKey("TypeId")]
        public MemberType MemberType { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
