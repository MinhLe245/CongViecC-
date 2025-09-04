using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLSach.DTO;
using QLSach.Models;
using QLSach.ViewModel;
using System.Linq;

namespace QLSach.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string keyword = "", int pageSize = 5, int pageIndex = 1)
        {
            if (pageIndex < 1)
                pageIndex = 1;

            var model = new ProductViewModel
            {
                PageSize = pageSize,
                PageIndex = pageIndex
            };

            IQueryable<Product> products = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                products = products.Where(p =>
                    p.Name.Contains(keyword) ||
                    (p.Category != null && p.Category.Name.Contains(keyword))
                );
            }

            model.TotalItem = products.Count();

            model.Products = products
                .OrderBy(p => p.Id) 
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDTO(
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.Category != null ? p.Category.Name : "" 
                ))
                .ToList();

            return View(model);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }
        

        [HttpPost]
        public IActionResult Create(string name,double price,string description,int idcategory)
        {
            var p = new Product();
            p.Name = name;
            p.Price = (decimal)price;
            p.Description = description;
            p.IdCategory = idcategory;



            _context.Products.Add(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
    
}
