using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Shared.Models
{
    public class MemberType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } // Student/Faculty/Scholar/External

        public int MaxBooksAllowed { get; set; }
        public int BorrowDurationDays { get; set; }
        public decimal DailyFineAmount { get; set; }
    }
}
