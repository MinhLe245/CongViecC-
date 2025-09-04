using Microsoft.AspNetCore.Mvc;
using QLSinhVien.DTO;
using QLSinhVien.Models;
using QLSinhVien.ViewModel;

namespace QLSinhVien.Controllers
{
    public class ClassController : Controller
    {
        private readonly AppDBContext _context;
        public ClassController(AppDBContext context)
        {
            _context = context;

        }

        public IActionResult Index(string keyword = "", int pageSize = 20, int pageIndex = 1)
        {
            var model = new ClassViewModel();
            model.PageSize = pageSize;
            model.PageIndex = pageIndex;
            IQueryable<Class> ls = _context.Classes;
            if (!string.IsNullOrEmpty(keyword))
            {
                ls = ls.Where(e => e.Name.Contains(keyword));
            }
            model.TotalItem = ls.Count();
            model.Classes = ls.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(e => new ClassDTO
            {
                Id = e.Id,
                Name = e.Name,


            }).ToList();
                return View(model);
            }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(ClassViewModel  model)

        {

            var cl=new Class();
            cl.Name = model.Request.Name;
            _context.Classes.Add(cl);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Update(int id)
        {

            var cl = _context.Classes.Where(e => e.Id == id).Select(e => new ClassDTO 
            {
                Id=e.Id,
                Name=e.Name,
                
            
            }).FirstOrDefault();
            var classViewModel = new ClassViewModel();
            classViewModel.Response = cl;
            return View (classViewModel);
        }
        [HttpPost]
        public IActionResult Update(ClassViewModel model)
        {
            var cl = _context.Classes.Where(e => e.Id == model.Request.Id).FirstOrDefault();
            if (cl != null)
            {
                cl.Name =model.Request.Name;
                _context.SaveChanges ();
            }
            return RedirectToAction("Index");



        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var cl = _context.Classes.Where(e => e.Id == id).Select(e => new ClassDTO
            {
                Id = e.Id,
                Name=e.Name,


            }).
            FirstOrDefault();
            var classViewModel = new ClassViewModel();
            classViewModel.Response = cl;
            return View (classViewModel);

        }
        [HttpPost]
        public IActionResult Delete(ClassViewModel model)
        {
            var cl = _context.Classes.Where(e => e.Id == model.Request.Id).FirstOrDefault();
            if (cl != null)
            {
                var students = _context.Students.Where(e => e.ClassId == model.Request.Id).ToList();
                if(students.Count > 0)
                {
                    _context.Students.RemoveRange();
                }
                _context.Classes.Remove(cl);
                _context.SaveChanges();

            }
            return RedirectToAction("Index");
        }

    }
}

