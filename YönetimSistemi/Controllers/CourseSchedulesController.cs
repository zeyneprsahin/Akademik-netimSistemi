using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YönetimSistemi.Domain.Entities;
using YönetimSistemi.Infrastructure.Data;

namespace YönetimSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CourseSchedulesController : Controller
    {
        private readonly AppDbContext _context;

        public CourseSchedulesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var schedules = await _context.CourseSchedules
                .Include(cs => cs.Course)
                .Include(cs => cs.Classroom)
                .ToListAsync();

            return View(schedules);
        }

        public IActionResult Create()
        {
            ViewBag.Courses = new SelectList(_context.Courses, "Id", "Name");
            ViewBag.Classrooms = new SelectList(_context.Classrooms, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CourseSchedule schedule)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new SelectList(_context.Courses, "Id", "Name");
                ViewBag.Classrooms = new SelectList(_context.Classrooms, "Id", "Name");
                return View(schedule);
            }

            _context.CourseSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var schedule = await _context.CourseSchedules.FindAsync(id);

            if (schedule == null)
                return NotFound();

            ViewBag.Courses = new SelectList(_context.Courses, "Id", "Name", schedule.CourseId);
            ViewBag.Classrooms = new SelectList(_context.Classrooms, "Id", "Name", schedule.ClassroomId);

            return View(schedule);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CourseSchedule schedule)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new SelectList(_context.Courses, "Id", "Name", schedule.CourseId);
                ViewBag.Classrooms = new SelectList(_context.Classrooms, "Id", "Name", schedule.ClassroomId);
                return View(schedule);
            }

            _context.CourseSchedules.Update(schedule);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var schedule = await _context.CourseSchedules
                .Include(cs => cs.Course)
                .Include(cs => cs.Classroom)
                .FirstOrDefaultAsync(cs => cs.Id == id);

            if (schedule == null)
                return NotFound();

            return View(schedule);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var schedule = await _context.CourseSchedules.FindAsync(id);

            if (schedule != null)
            {
                _context.CourseSchedules.Remove(schedule);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
