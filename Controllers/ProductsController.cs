using _8bits.Models;
using _8bits.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace _8bits.Controllers
{
    [Route("/Admin/[controller]/{action=Index}/{id?}")]             // Controller for managing products for the admin.
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private const int PageSize = 10;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index(int pageIndex = 1, string? search = null, string? brand = null, string? category = null, string? sort = null)         //display the list of products.
        {
            var query = _context.Products.AsQueryable();            //query for all products in db.

            if (!string.IsNullOrEmpty(search))                                              
                query = query.Where(p => p.Name.Contains(search));      //search filter
            if (!string.IsNullOrEmpty(brand))
                query = query.Where(p => p.Brand.Contains(brand));      //brand filter.
            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category.Contains(category));    //category filter.

            query = sort switch         //sorting order.
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderByDescending(p => p.Id)
            };

            int totalPages = (int)Math.Ceiling(query.Count() / (double)PageSize);               //gets total number of pages for products to be shown.
            var products = query.Skip((pageIndex - 1) * PageSize).Take(PageSize).ToList();

            ViewBag.PageIndex = pageIndex;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }

        public IActionResult Create() => View();            //display creation form for creating new product.

        [HttpPost]
        public IActionResult Create(Productlist _product)
        {
            if (_product.ImageFile == null)     // Check if image file is provided.
                ModelState.AddModelError("ImageFile", "The image file is required");

            if (!ModelState.IsValid) return View(_product);

            string newFileName = $"{DateTime.Now:yyyyMMddHHmmssfff}{Path.GetExtension(_product.ImageFile.FileName)}";       // Saves the uploaded image.
            string imageFullPath = Path.Combine(_environment.WebRootPath, "products", newFileName);

            using (var stream = System.IO.File.Create(imageFullPath))
            {
                _product.ImageFile.CopyTo(stream);
            }

            var product = new Product           //creates new product.
            {
                Name = _product.Name,
                Brand = _product.Brand,
                Category = _product.Category,
                Price = _product.Price,
                Stock = _product.Stock,
                ImageFileName = newFileName,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)           //edit existing product.
        {
            var product = _context.Products.Find(id);
            if (product == null) return RedirectToAction("Index");

            var productModel = new Productlist
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Price = product.Price,
                Stock = product.Stock
            };

            ViewData["ProductId"] = product.Id;
            ViewData["ImageFileName"] = product.ImageFileName;
            return View(productModel);
        }

        [HttpPost]
        public IActionResult Edit(int id, Productlist _product)             //update existing product.
        {
            var product = _context.Products.Find(id);
            if (product == null) return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                ViewData["ProductId"] = product.Id;
                ViewData["ImageFileName"] = product.ImageFileName;
                return View(_product);
            }

            if (_product.ImageFile != null)
            {
                string oldImagePath = Path.Combine(_environment.WebRootPath, "products", product.ImageFileName);        // Deletes old image.
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
                string newFileName = $"{DateTime.Now:yyyyMMddHHmmssfff}{Path.GetExtension(_product.ImageFile.FileName)}";       // Saves new image.
                string newImagePath = Path.Combine(_environment.WebRootPath, "products", newFileName);

                using (var stream = System.IO.File.Create(newImagePath))
                {
                    _product.ImageFile.CopyTo(stream);
                }

                product.ImageFileName = newFileName;
            }

            product.Name = _product.Name;
            product.Brand = _product.Brand;
            product.Category = _product.Category;
            product.Price = _product.Price;
            product.Stock = _product.Stock;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)         //deletes product.
        {
            var product = _context.Products.Find(id);
            if (product == null) return RedirectToAction("Index");

            // Delete the product's image
            string imageFullPath = Path.Combine(_environment.WebRootPath, "products", product.ImageFileName);
            if (System.IO.File.Exists(imageFullPath))
            {
                System.IO.File.Delete(imageFullPath);
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
