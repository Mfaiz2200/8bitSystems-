using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using _8bits.Models;
using _8bits.Services;

namespace _8bits.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext context;

        public OrderController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder()  //method to create an order from the cart.
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var payment = await context.Payment.FirstOrDefaultAsync(p => p.UserId == userId);  //checks if user has payment id.

            if (payment == null)
            {
                return RedirectToAction("UpdatePayment", "Profile");        //takes them to payment page if no payment.
            }

            var cartItems = await context.Cart   //query to get all items in cart for current user and to include product info.
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .ToListAsync();

            if (!cartItems.Any())  
            {
                return RedirectToAction("Index", "Cart");  //redirects to cart if cart is empty.
            }

            decimal totalPrice = cartItems.Sum(item => item.Quantity * item.Product.Price); //calculate total value of order.

            var order = new Order           //creates the orde with neccessary information needed.
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalPrice = totalPrice,
                OrderItems = cartItems.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    Price = item.Product.Price,
                    Quantity = item.Quantity
                }).ToList()
            };

            context.Order.Add(order);  //adds order to databse.

            context.Cart.RemoveRange(cartItems);    //empties the cart.

            await context.SaveChangesAsync(); 

            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = await context.Order            //query ro get all orders by user id and shows by newest in descending order.
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}
