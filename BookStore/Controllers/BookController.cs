using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Models;
using System.Linq;

namespace BookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. TRANG CHỦ
        public IActionResult Index()
        {
            var books = _context.Books.Include(b => b.Category).ToList();
            var categories = _context.Categories.Include(c => c.Books).ToList();
            ViewBag.Categories = categories;
            return View(books);
        }

        // 2. XEM CHI TIẾT SÁCH (DETAILS)
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var book = _context.Books.Include(b => b.Category).FirstOrDefault(m => m.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }

        // 3. THÊM MỚI SÁCH (CREATE)
        public IActionResult Create()
        {
            ViewBag.CategoryId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Id,Title,Author,Price,Description,Image,CategoryId")] Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // 4. CHỈNH SỬA SÁCH (EDIT)
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = _context.Books.Find(id);
            if (book == null) return NotFound();

            ViewBag.CategoryId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Id,Title,Author,Price,Description,Image,CategoryId")] Book book)
        {
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.Id == book.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Categories, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // 5. XÓA SÁCH (DELETE)
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var book = _context.Books.Include(b => b.Category).FirstOrDefault(m => m.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    } // Đóng class
} // Đóng namespace