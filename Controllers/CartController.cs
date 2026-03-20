using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using _8bits.Models;
using _8bits.Services;

namespace _8bits.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()      //used to get userid
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }


        public async Task<IActionResult> Index()        //method to display all products in cart.
        {
            string userId = GetUserId();

            var cartItems = await (from cart in _context.Cart               //query to get all products based on userid and getting products details from products table.
                                   join product in _context.Products on cart.ProductId equals product.Id
                                   where cart.UserId == userId
                                   select new CartItemViewModel
                                   {
                                       CartId = cart.Id,
                                       ProductId = product.Id,
                                       ProductName = product.Name,
                                       Brand = product.Brand,
                                       Price = product.Price,
                                       Quantity = cart.Quantity
                                   }).ToListAsync();

            decimal totalPrice = cartItems.Sum(item => item.Price * item.Quantity);  //gets total value of products based on quantity and price.

            ViewBag.TotalPrice = totalPrice;        //passes totalprice to the view.

            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)   //method to add item to cart.
        {
            string userId = GetUserId();

            var cartItem = await _context.Cart.FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId); //checks if item is already in users cart.

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;      //if it exist then increments the quantity.
            }
            else
            {
                cartItem = new Cart     //creates new cart item.
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity
                };
                _context.Cart.Add(cartItem);        //adds to cart.
            }

            await _context.SaveChangesAsync();      //saves changes in db.

            return RedirectToAction("Index", "Store");
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()     //function used to get number of items in cart to display.
        {
            string userId = GetUserId();            //query to get the count.
            var cartCount = await _context.Cart
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);

            return Json(cartCount);  //return count as json for javascript in layout.
        }

        [HttpPost]
        public async Task<IActionResult> DecreaseQuantity(int id)       //method to remove or decrease quannity of item.
        {
            string userId = GetUserId();
            var cartItem = await _context.Cart.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);  

            if (cartItem != null)       //check if quanity is more than 1
            {   
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity -= 1;     //decrease quanity by one.
                }
                else
                {
                    _context.Cart.Remove(cartItem); //if one removes item.
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
