using LibrarySystem.Repository.Data;
using LibrarySystem.Repository.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Controllers
{
    public class PublicationController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Connect our database context
        public PublicationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: Show all publications
        public async Task<IActionResult> Index()
        {
            var publications = await _context.Publications.ToListAsync();
            return View(publications);
        }

        // 2. GET: Show the "Add Publication" form page
        public IActionResult Create()
        {
            return View();
        }

        // 3. POST: Save the new publication to the database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Publication publication)
        {
            if (ModelState.IsValid)
            {
                _context.Add(publication);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(publication);
        }

        // 4. GET: Show the "Edit Publication" form page
        public async Task<IActionResult> Edit(int id)
        {
            var publication = await _context.Publications.FindAsync(id);
            if (publication == null)
            {
                return NotFound();
            }
            return View(publication);
        }

        // 5. POST: Save the updated publication to the database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Publication publication)
        {
            if (id != publication.PublicationId) // Assuming your property name is Id
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(publication);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(publication);
        }
    }
}
