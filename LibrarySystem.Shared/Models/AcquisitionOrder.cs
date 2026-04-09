using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Shared.Models
{
    public class AcquisitionOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Vendor { get; set; }

        public DateTime OrderDate { get; set; }
        
        public bool IsReceived { get; set; }
    }
}
