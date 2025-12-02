using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Controllers
{
    public class MemberController : Controller
    {

        private readonly ApplicationDbContext _context;
        public MemberController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> Index(string searchString)
        {
            if (_context.Members == null)
            {
                return Problem("Entity set 'LibraryApp.Category' is null.");
            }
            var Cat = from m in _context.Members select m;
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
        public async Task<IActionResult> Create([Bind("Id,Name,PhoneNo,Email,Address,CardType,MemberNo")] Member member)
        {
            if (ModelState.IsValid)
            {
                _context.Add(member);
                await _context.SaveChangesAsync();
                TempData["success"] = "Member added Successfully";
                return RedirectToAction(nameof(Index),"Member");
            }
            return View(member);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mem = await _context.Members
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

            var lib = await _context.Members.FindAsync(id);
            if (lib == null)
            {
                return NotFound();
            }
            return View(lib);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,PhoneNo,Email,Address,CardType,MemberNo")] Member member)
        {
            if (id != member.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(member);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MemberExists(member.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["success"] = "Member data updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        private bool MemberExists(int id)
        {
            return _context.Members.Any(e => e.Id == id);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lib = await _context.Members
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
            var mem = await _context.Members.FindAsync(id);
            if (mem != null)
            {
                _context.Members.Remove(mem);
            }

            await _context.SaveChangesAsync();
            TempData["success"] = "Member removed from the library Successfully";
            return RedirectToAction(nameof(Index),"Member");
        }




    }


}

