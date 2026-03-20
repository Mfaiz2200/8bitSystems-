using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace _8bits.Models
{
    public class Product        //for products.
    {
        public int Id { get; set; }
        
        [MaxLength(100)]   
        public string Name { get; set; } = "";
        
        [MaxLength(100)]
        public string Brand { get; set; } = "";
        
        [MaxLength(100)]
        public string Category { get; set; } = "";
        
        [Precision(16, 2)]
        public decimal Price { get; set; }
        
        [MaxLength(100)]
        public int Stock { get; set; }
        
        [MaxLength(100)]
        public string ImageFileName { get; set; } = "";
        
        public DateTime CreatedAt { get; set; }

    }
}
