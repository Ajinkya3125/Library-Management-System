using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Shared.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string AccessionNo { get; set; }

        public string ClassificationNo { get; set; }
        
        [Required]
        public string Title { get; set; }
        
        public string Author { get; set; }
        public string Publisher { get; set; }
        public string PlaceOfPublication { get; set; }
        public int Year { get; set; }
        public string Edition { get; set; }
        public string Series { get; set; }
        public int Pages { get; set; }
        public decimal Price { get; set; }
        public string Isbn { get; set; }
        
        [Required]
        public string Status { get; set; } = "Available"; // Available/Issued/Lost
    }
}
