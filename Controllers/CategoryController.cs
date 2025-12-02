using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Categories == null)
            {
                return Problem("Entity set 'LibraryApp.Category' is null.");
            }
            var Cat = from m in _context.Categories select m;
            if (!string.IsNullOrEmpty(searchString))
            {
                Cat=Cat.Where(s=>s.CategoryName!.ToUpper().Contains(searchString.ToUpper()));
            }
            return View(await Cat.ToListAsync());
        }
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CategoryName")] Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                TempData["success"] = "New Category Added to the Library";
                return RedirectToAction(nameof(Index),"Category");
            }
            return View(category);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lib = await _context.Categories.FindAsync(id);
            if (lib == null)
            {
                return NotFound();
            }
            return View(lib);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CategoryName")] Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["success"] = "Category Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }
        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lib = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lib == null)
            {
                return NotFound();
            }

            return View(lib);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lib = await _context.Categories.FindAsync(id);
            if (lib != null)
            {
                _context.Categories.Remove(lib);
            }

            await _context.SaveChangesAsync();
            TempData["success"] = "Category removed from the Library";
            return RedirectToAction(nameof(Index),"Category");
        }




    }
}
