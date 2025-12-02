using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Controllers
{
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Staffs == null)
            {
                return Problem("Entity set 'LibraryApp.Category' is null.");
            }
            var Cat = from m in _context.Staffs select m;
            if (!string.IsNullOrEmpty(searchString))
            {
                Cat = Cat.Where(s => s.Name!.ToUpper().Contains(searchString.ToUpper()));
            }
            return View(await Cat.ToListAsync());
        }
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,StaffNo,PhoneNumber,Email,Address")] Staff staff)
        {
            if (ModelState.IsValid)
            {
                _context.Add(staff);
                await _context.SaveChangesAsync();
                TempData["success"] = "Staff added Successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(staff);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mem = await _context.Staffs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mem == null)
            {
                return NotFound();
            }

            return View(mem);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lib = await _context.Staffs.FindAsync(id);
            if (lib == null)
            {
                return NotFound();
            }
            return View(lib);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,StaffNo,PhoneNumber,Email,Address")] Staff staff)
        {
            if (id != staff.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(staff);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StaffExists(staff.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["success"] = "Staff Data updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(staff);
        }
        private bool StaffExists(int id)
        {
            return _context.Staffs.Any(e => e.Id == id);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lib = await _context.Staffs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lib == null)
            {
                return NotFound();
            }

            return View(lib);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mem = await _context.Staffs.FindAsync(id);
            if (mem != null)
            {
                _context.Staffs.Remove(mem);
            }

            await _context.SaveChangesAsync();
            TempData["success"] = "Staff removed  Successfully";
            return RedirectToAction(nameof(Index));
        }




    }


}

    

