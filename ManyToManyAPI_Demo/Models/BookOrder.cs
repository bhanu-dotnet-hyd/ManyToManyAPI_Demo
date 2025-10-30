using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManyToManyAPI_Demo.Models
{
    [PrimaryKey(nameof(BookId), nameof(OrderId))]
    public class BookOrder
    {
        public int BookId { get; set; }
        public Book Book { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}