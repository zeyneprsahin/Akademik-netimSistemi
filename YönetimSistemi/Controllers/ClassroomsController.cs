using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YönetimSistemi.Domain.Entities;
using YönetimSistemi.Infrastructure.Data;

namespace YönetimSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClassroomsController : Controller
    {
        private readonly AppDbContext _context;

        public ClassroomsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Classrooms.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Classroom classroom)
        {
            if (!ModelState.IsValid)
                return View(classroom);

            _context.Classrooms.Add(classroom);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var classroom = await _context.Classrooms.FindAsync(id);

            if (classroom == null)
                return NotFound();

            return View(classroom);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Classroom classroom)
        {
            if (!ModelState.IsValid)
                return View(classroom);

            _context.Classrooms.Update(classroom);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var classroom = await _context.Classrooms.FindAsync(id);

            if (classroom == null)
                return NotFound();

            return View(classroom);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var classroom = await _context.Classrooms.FindAsync(id);

            if (classroom != null)
            {
                _context.Classrooms.Remove(classroom);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}