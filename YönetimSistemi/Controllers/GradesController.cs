using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YönetimSistemi.Domain.Entities;
using YönetimSistemi.Infrastructure.Data;

namespace YönetimSistemi.Controllers
{
    [Authorize(Roles = "Admin,Instructor")]
    public class GradesController : Controller
    {
        private readonly AppDbContext _context;

        public GradesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var grades = await _context.Grades
                .Include(g => g.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(g => g.Enrollment)
                    .ThenInclude(e => e.Course)
                .ToListAsync();

            return View(grades);
        }

        public IActionResult Create()
        {
            ViewBag.Enrollments = new SelectList(
                _context.Enrollments
                    .Include(e => e.Student)
                    .Include(e => e.Course)
                    .Select(e => new
                    {
                        e.Id,
                        Display = e.Student!.FullName + " - " + e.Course!.Name
                    }),
                "Id",
                "Display"
            );

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Grade grade)
        {
            grade.Average = (grade.Midterm * 0.4) + (grade.Final * 0.6);
            grade.LetterGrade = CalculateLetterGrade(grade.Average);

            if (!ModelState.IsValid)
            {
                ViewBag.Enrollments = new SelectList(
                    _context.Enrollments
                        .Include(e => e.Student)
                        .Include(e => e.Course)
                        .Select(e => new
                        {
                            e.Id,
                            Display = e.Student!.FullName + " - " + e.Course!.Name
                        }),
                    "Id",
                    "Display"
                );

                return View(grade);
            }

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var grade = await _context.Grades.FindAsync(id);

            if (grade == null)
                return NotFound();

            ViewBag.Enrollments = new SelectList(
                _context.Enrollments
                    .Include(e => e.Student)
                    .Include(e => e.Course)
                    .Select(e => new
                    {
                        e.Id,
                        Display = e.Student!.FullName + " - " + e.Course!.Name
                    }),
                "Id",
                "Display",
                grade.EnrollmentId
            );

            return View(grade);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Grade grade)
        {
            grade.Average = (grade.Midterm * 0.4) + (grade.Final * 0.6);
            grade.LetterGrade = CalculateLetterGrade(grade.Average);

            if (!ModelState.IsValid)
            {
                ViewBag.Enrollments = new SelectList(
                    _context.Enrollments
                        .Include(e => e.Student)
                        .Include(e => e.Course)
                        .Select(e => new
                        {
                            e.Id,
                            Display = e.Student!.FullName + " - " + e.Course!.Name
                        }),
                    "Id",
                    "Display",
                    grade.EnrollmentId
                );

                return View(grade);
            }

            _context.Grades.Update(grade);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var grade = await _context.Grades
                .Include(g => g.Enrollment)
                    .ThenInclude(e => e.Student)
                .Include(g => g.Enrollment)
                    .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (grade == null)
                return NotFound();

            return View(grade);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grade = await _context.Grades.FindAsync(id);

            if (grade != null)
            {
                _context.Grades.Remove(grade);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private string CalculateLetterGrade(double average)
        {
            if (average >= 90) return "AA";
            if (average >= 80) return "BA";
            if (average >= 70) return "BB";
            if (average >= 60) return "CB";
            if (average >= 50) return "CC";
            return "FF";
        }
    }
}