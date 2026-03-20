using _8bits.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _8bits.Services
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }               //manages database interaction and how the relationship between tables.

        public DbSet<Product> Products { get; set; }

        public DbSet<Address> Address { get; set; }

        public DbSet<Payment> Payment { get; set; }

        public DbSet<Cart> Cart {  get; set; }

        public DbSet<Order> Order { get; set; }

        public DbSet<OrderItem> OrderItem { get; set; }

    }
}
