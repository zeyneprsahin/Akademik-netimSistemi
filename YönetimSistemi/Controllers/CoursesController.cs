using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YönetimSistemi.Domain.Entities;
using YönetimSistemi.Infrastructure.Data;

namespace YönetimSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CoursesController : Controller
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructor)
                .ToListAsync();

            return View(courses);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.Instructors = new SelectList(_context.Instructors, "Id", "FullName");
            ViewBag.Semesters = new SelectList(_context.Semesters, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Course course)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
                ViewBag.Instructors = new SelectList(_context.Instructors, "Id", "FullName");
                ViewBag.Semesters = new SelectList(_context.Semesters, "Id", "Name");
                return View(course);
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", course.DepartmentId);
            ViewBag.Instructors = new SelectList(_context.Instructors, "Id", "FullName", course.InstructorId);
            ViewBag.Semesters = new SelectList(_context.Semesters, "Id", "Name", course.SemesterId);
            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Course course)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", course.DepartmentId);
                ViewBag.Instructors = new SelectList(_context.Instructors, "Id", "FullName", course.InstructorId);
                ViewBag.Semesters = new SelectList(_context.Semesters, "Id", "Name", course.SemesterId);
                return View(course);
            }

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}