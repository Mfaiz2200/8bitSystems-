using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace _8bits.Models
{
    public class Productlist            //to get products for product controller.
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        [MaxLength(100)]
        public string Brand { get; set; } = "";

        [Required, MaxLength(100)]
        public string Category { get; set; } = "";

        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Stock { get; set; }

        public  IFormFile? ImageFile{ get; set; }


    }
}
