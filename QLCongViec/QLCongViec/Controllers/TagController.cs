using Microsoft.AspNetCore.Mvc;
using QLCongViec.Models;
using QLCongViec.ViewModel;
using QLCongViec.DTO;

namespace QLCongViec.Controllers
{
    public class TagController : Controller
    {

        private readonly AppDbContext _context;
        public TagController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index(string keyWord = "", int pageSize = 5, int pageIndex = 1)
        {
            var model = new TagViewModel();
            model.PageSize = pageSize;
            model.PageIndex = pageIndex;
            IQueryable<Tag> tg=_context.Tags;
            if(!string.IsNullOrEmpty(keyWord))
            {
                tg = tg.Where(t => t.Name.Contains(keyWord));
            }
            model.TotalItem = tg.Count();
            model.Tags = tg.Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(e=>new TagDTO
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
        public IActionResult  Create(TagViewModel model)
        {
            var tg = new Tag();
            tg.Name = model.Request.Name;
            _context.Tags.Add(tg);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var tg = _context.Tags.Where(t => t.Id == id).Select(t => new TagDTO
            {

                Id = t.Id,
                Name = t.Name,
            }).FirstOrDefault();
            var tagViewModel = new TagViewModel();
            tagViewModel.Response = tg;
            return View(tagViewModel);

        }
        [HttpPost]
        public IActionResult Update(TagViewModel model)
        {
            var tg = _context.Tags.Where(t=>t.Id == model.Request.Id).FirstOrDefault();
            if(tg !=null)
            {
                tg.Name = model.Request.Name;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var tg = _context.Tags.Where(e => e.Id == id).Select(e => new TagDTO
            {
                Id=e.Id,
                Name = e.Name,

            }).FirstOrDefault();
            var tagViewModel = new TagViewModel();
            tagViewModel.Response = tg;
            return View(tagViewModel);
        }
        [HttpPost]
        public IActionResult Delete(TagViewModel model)
        {
            var tg = _context.Tags.FirstOrDefault(e => e.Id == model.Request.Id);
            if (tg != null)
            {
                var taskitems = _context.TaskItems.Where(e => e.TagId == model.Request.Id).ToList();
                if (taskitems.Any())
                {
                    _context.TaskItems.RemoveRange(taskitems);
                }

                _context.Tags.Remove(tg);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
