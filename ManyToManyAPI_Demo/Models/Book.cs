using System.ComponentModel.DataAnnotations;

namespace ManyToManyAPI_Demo.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        [Range(0, double.MaxValue)]
        public double Price { get; set; }

        // Navigation property
        public ICollection<BookOrder> Orders { get; set; }
    }

}
