using _8bits.Models;
using _8bits.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace _8bits.Controllers
{
    public class StoreController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 16;

        public StoreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(int pageIndex = 1, string? search = null, string? brand = null, string? category = null, string? sort = null)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search));
            if (!string.IsNullOrEmpty(brand))
                query = query.Where(p => p.Brand.Contains(brand));
            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category.Contains(category));

            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderByDescending(p => p.Price) 
            };

            int totalPages = (int)Math.Ceiling(query.Count() / (double)PageSize);
            var products = query.Skip((pageIndex - 1) * PageSize).Take(PageSize).ToList();

            ViewBag.Products = products;
            ViewBag.PageIndex = pageIndex;
            ViewBag.TotalPages = totalPages;

            return View(new Store
            {
                Search = search,
                Brand = brand,
                Category = category,
                Sort = sort
            });
        }
    }
}
