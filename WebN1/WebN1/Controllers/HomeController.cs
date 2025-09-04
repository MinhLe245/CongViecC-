using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebN1.Models;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(int? categoryId)
    {
        var categories = _context.Categories.ToList();

        var productsQuery = _context.Products.Include(p => p.Category).AsQueryable();

        if (categoryId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
        }

        var vm = new HomeViewModel
        {
            Categories = categories,
            Products = productsQuery.ToList()
        };

        return View(vm);
    }
    public IActionResult Privacy()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }
}
