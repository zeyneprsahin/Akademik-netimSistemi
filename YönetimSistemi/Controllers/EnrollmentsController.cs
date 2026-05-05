using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YönetimSistemi.Domain.Entities;
using YönetimSistemi.Infrastructure.Data;

namespace YönetimSistemi.Controllers
{
    [Authorize]
    public class EnrollmentsController : Controller
    {
        private readonly AppDbContext _context;

        public EnrollmentsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> AvailableCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructor)
                .ToListAsync();

            return View(courses);
        }

        [HttpPost]
        public async Task<IActionResult> SelectCourse(int courseId)
        {
            var userName = User.Identity?.Name;

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.UserName == userName);

            if (student == null)
            {
                TempData["Error"] = "Bu kullanıcıya ait öğrenci kaydı bulunamadı.";
                return RedirectToAction("AvailableCourses");
            }

            var alreadySelected = await _context.Enrollments
                .AnyAsync(e => e.StudentId == student.Id && e.CourseId == courseId);

            if (alreadySelected)
            {
                TempData["Error"] = "Bu dersi zaten seçtiniz.";
                return RedirectToAction("AvailableCourses");
            }

            var enrollment = new Enrollment
            {
                StudentId = student.Id,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ders seçme işlemi başarılı!";
            return RedirectToAction("MyCourses");
        }

        public async Task<IActionResult> MyCourses()
        {
            var userName = User.Identity?.Name;

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.UserName == userName);

            if (student == null)
            {
                TempData["Error"] = "Böyle bir öğrenci kaydı bulunamadı. Kontrol edinizç";
                return View(new List<Enrollment>());
            }

            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                .ThenInclude(c => c.Department)
                .Include(e => e.Course)
                .ThenInclude(c => c.Instructor)
                .Where(e => e.StudentId == student.Id)
                .ToListAsync();

            return View(enrollments);
        }
    }
}
