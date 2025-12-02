using System.Collections.Generic;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Controllers
{


    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> Index(string BookCat, string searchString)
        {
            if (_context.Books == null)
            {
                return Problem("Entity set 'LibraryApp.Book' is null.");
            }
            IQueryable<string> bookQuery = from m in _context.Books
                                           orderby m.CategoryName
                                           select m.CategoryName;
            var bookList = from m in _context.Books select m;
            if (!string.IsNullOrEmpty(searchString))
            {
                bookList = bookList.Where(s => s.Title!.ToUpper().Contains(searchString.ToUpper()));
            }
            if (!string.IsNullOrEmpty(BookCat))
            {
                bookList = bookList.Where(x => x.CategoryName == BookCat);
            }
            var bookCategoryVM = new BookCategory
            {
                Categories = new SelectList(await bookQuery.Distinct().ToListAsync()),
                Books = await bookList.ToListAsync()
            };
            return View(bookCategoryVM);
        } 
        public   IActionResult Create()
        {
            var categories= _context.Categories.ToList();
            ViewBag.Categories = categories;
            
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,BookNo,Author,CategoryName,AddedDate,Form")] Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                TempData["success"] = "New Book Added to the Library";
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,[Bind("Id,Title,BookNo,Author,CategoryName,Form")] Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["success"] = "Book Successfully edited";
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lib = await _context.Books
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lib == null)
            {
                return NotFound();
            }

            return View(lib);
        }

        // POST: Libs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lib = await _context.Books.FindAsync(id);
            if (lib != null)
            {
                _context.Books.Remove(lib);
            }

            await _context.SaveChangesAsync();
            TempData["success"] = "Book removed Successfully";
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
        public IActionResult Borrow(string bookTitle)
        {
            var modela = new BorrowedBook
            {
                Title = bookTitle
            };
           
            return View(modela);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow([Bind("Id,Title,MemberNo,BorrowedDate,ExpectedDate,ReturnedDate")] BorrowedBook borrowed)
        {
            var exists=_context.Members.Any(m=>m.MemberNo== borrowed.MemberNo);
            if (exists)
            {
                _context.Add(borrowed);
                await _context.SaveChangesAsync();
                TempData["success"] = "Borrowed Book saved successfully";
                return RedirectToAction(nameof(Available));
            }
            if (!exists)
            {
                ModelState.AddModelError("MemberNo","Not a Valid Member");
            }

            return View(borrowed);
        }
        public async Task< IActionResult> Available(string searchString) 
        {
            var bmn= from m in _context.BorrowedBooks where m.ReturnedDate == null select m.Title;
            var availableBook = from book in _context.Books
                                where !bmn.Contains(book.Title)
                                
                                select book;
            if (!string.IsNullOrEmpty(searchString))
            {
                availableBook = availableBook.Where(s => s.Title!.ToUpper().Contains(searchString.ToUpper()));
            }
            return View(await availableBook.ToListAsync());



        }
        public async Task< IActionResult> Return(string searchString) 
        {
            var borrowed= from m in _context.BorrowedBooks where m.ReturnedDate==null
                         select m;
            if (!string.IsNullOrEmpty(searchString))
            {
                borrowed = borrowed.Where(s => s.Title!.ToUpper().Contains(searchString.ToUpper()));
            }
            return View(await borrowed.ToListAsync());
        }
        
        public async Task<IActionResult> Returned(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookBor = await _context.BorrowedBooks.FindAsync(id);

            if (bookBor == null)
            {
                return NotFound();
            }
           
            return View(bookBor);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Returned(int id, [Bind("Id,Title,MemberNo,BorrowedDate,ExpectedDate,ReturnedDate")] BorrowedBook borrowed)
        {
            borrowed.ReturnedDate = DateTime.Now;
           
            if (id != borrowed.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(borrowed);
                await _context.SaveChangesAsync();
                TempData["success"] = "Book Officially Returned";

                return RedirectToAction(nameof(Return));
            }
            return View(borrowed);
        }


    }  
}
