using System.ComponentModel.DataAnnotations;

namespace HMVC.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, ErrorMessage="Book Name's length should be less than 50")]
        public string BookName { get; set; }
        [Required]
        [StringLength(20, ErrorMessage="Genre length should be less than 20")]
        public string Genre { get; set; }
        public bool AvailabilityStatus { get; set; }
    }
}
