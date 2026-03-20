using System.ComponentModel.DataAnnotations.Schema;

namespace _8bits.Models
{
    public class OrderItem          //to manage products within orders.
    {
        public int Id { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public required string ProductName { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public virtual Order? Order { get; set; }

        public virtual Product? Product { get; set; }
    }
}
