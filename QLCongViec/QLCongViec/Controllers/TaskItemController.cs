using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLCongViec.DTO;
using QLCongViec.Models;
using QLCongViec.ViewModel;

namespace QLCongViec.Controllers
{
    public class TaskItemController : Controller
    {
        private readonly AppDbContext _context;
        public TaskItemController(AppDbContext context)
        {
            _context = context;
        }

        // ================== INDEX ==================
        public IActionResult Index(string Keyword = "", int tagId = 0, int pageSize = 6, int pageIndex = 1)
        {
            IQueryable<TaskItem> tm = _context.TaskItems.Include(p => p.Tag);

            if (!string.IsNullOrEmpty(Keyword))
            {
                var lowerKey = Keyword.ToLower();
                tm = tm.Where(p => p.Name.ToLower().Contains(lowerKey));
            }
            if (tagId > 0)
            {
                tm = tm.Where(p => p.TagId == tagId);
            }

            var model = new TaskItemViewModel
            {
                Keyword = Keyword,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalItem = tm.Count(),
                TaskItems = tm.OrderBy(p => p.Id)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new TaskItemDTO
                    {
                        Id = p.Id,
                        Name = p.Name,
                        IsCompleted = p.IsCompleted,
                        TagId = p.TagId,
                        TagName = p.Tag.Name
                    }).ToList(),

                Tags = _context.Tags.OrderBy(tg => tg.Name)
                    .Select(tg => new TagDTO
                    {
                        Id = tg.Id,
                        Name = tg.Name,
                    }).ToList()
            };

            return View(model);
        }

        // ================== CREATE ==================
        [HttpGet]
        public IActionResult Create()
        {
            var model = new TaskItemViewModel
            {
                Request = new TaskItemDTO { IsCompleted = false },
                Tags = _context.Tags
                    .Select(t => new TagDTO { Id = t.Id, Name = t.Name })
                    .ToList()
            };
            return PartialView("_Create", model);
        }

        [HttpPost]
        public IActionResult Create(TaskItemViewModel model)
        {
            if (ModelState.IsValid)
            {
                var task = new TaskItem
                {
                    Name = model.Request.Name,
                    IsCompleted = model.Request.IsCompleted,
                    TagId = model.Request.TagId
                };

                _context.TaskItems.Add(task);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            model.Tags = _context.Tags.Select(t => new TagDTO { Id = t.Id, Name = t.Name }).ToList();
            return PartialView("_Create", model);
        }

        // ================== UPDATE ==================
        [HttpGet]
        public IActionResult Update(int id)
        {
            var task = _context.TaskItems.AsNoTracking().FirstOrDefault(t => t.Id == id);
            if (task == null) return NotFound();

            var model = new TaskItemViewModel
            {
                Request = new TaskItemDTO
                {
                    Id = task.Id,
                    Name = task.Name,
                    IsCompleted = task.IsCompleted,
                    TagId = task.TagId
                },
                Tags = _context.Tags
                    .Select(t => new TagDTO { Id = t.Id, Name = t.Name })
                    .ToList()
            };
            return PartialView("_Update", model);
        }

        [HttpPost]
        public IActionResult Update(TaskItemViewModel model)
        {
            if (ModelState.IsValid)
            {
                var task = _context.TaskItems.FirstOrDefault(t => t.Id == model.Request.Id);
                if (task == null) return NotFound();

                task.Name = model.Request.Name;
                task.IsCompleted = model.Request.IsCompleted;
                task.TagId = model.Request.TagId;

                _context.TaskItems.Update(task);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            model.Tags = _context.Tags.Select(t => new TagDTO { Id = t.Id, Name = t.Name }).ToList();
            return PartialView("_Update", model);
        }

        // ================== DELETE ==================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var task = _context.TaskItems.FirstOrDefault(t => t.Id == id);
            if (task == null) return NotFound();

            var model = new TaskItemViewModel
            {
                Request = new TaskItemDTO
                {
                    Id = task.Id,
                    Name = task.Name,
                    IsCompleted = task.IsCompleted,
                    TagId = task.TagId
                }
            };
            return PartialView("_Delete", model);
        }

        [HttpPost]
        public IActionResult Delete(TaskItemViewModel model)
        {
            var task = _context.TaskItems.FirstOrDefault(t => t.Id == model.Request.Id);
            if (task == null) return NotFound();

            _context.TaskItems.Remove(task);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
