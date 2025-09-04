using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLSinhVien.Models;
using QLSinhVien.ViewModel;
using System.Reflection.Metadata;

namespace QLSinhVien.Controllers
{
    public class StudentController : Controller
    {

        private readonly AppDBContext _context;
        public StudentController(AppDBContext context)
        {

            _context = context;
        }
        public IActionResult Index(string keyword = "", int classId = 0, int pageSize = 5, int pageIndex = 1)
        {
            IQueryable<Student> st = _context.Students.Include(p => p.Class);

            // Lọc theo tên
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                st = st.Where(p => EF.Functions.Like(p.Name, $"%{keyword}%"));
            }

            // Lọc theo lớp
            if (classId > 0)
            {
                st = st.Where(p => p.ClassId == classId);
            }

            var totalItem = st.Count();

            var students = st.OrderBy(p => p.Id)
                             .Skip((pageIndex - 1) * pageSize)   
                             .Take(pageSize)
                             .Select(p => new DTO.StudentDTO
                             {
                                 Id = p.Id,
                                 Name = p.Name,
                                 DateOfBirth = p.DateOfBirth,
                                 NumberPhone = p.NumberPhone,
                                 ClassId = p.ClassId,           
                                 ClassName = p.Class.Name,
                             })
                             .ToList();

            var classes = _context.Classes.OrderBy(c => c.Name)
                                          .Select(c => new DTO.ClassDTO
                                          {
                                              Id = c.Id,
                                              Name = c.Name
                                          }).ToList();

            var model = new StudentViewModel
            {
                keyword = keyword,
                PageSize = pageSize,
                PageIndex = pageIndex,
                TotalItem = totalItem,
                Students = students,
                Classes = classes
            };

            return View(model);
        }

    }
}
