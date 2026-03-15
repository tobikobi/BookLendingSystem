using System.ComponentModel.DataAnnotations;

namespace HCL.Models
{
    public class BookDetail
    {
        [Key]
        public int Id { get; set; }

        [StringLength(35)]
        public string BookName {  get; set; }

        [StringLength(35)]
        public string Genre {  get; set; }
        public bool Availability {  get; set; }
    }
}
