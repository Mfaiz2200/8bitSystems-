using System.ComponentModel.DataAnnotations;

namespace _8bits.Models
{
    public class Cart               //model of neccessary fields for shopping cart.
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string UserId { get; set; } 

        [Required]
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public virtual Product? Product { get; set; }
    }
}
