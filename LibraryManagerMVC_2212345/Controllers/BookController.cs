using DataLayer;
using DataLayer.Models;
using DataLayer.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagerMVC_2212345.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepository _repo;
        private readonly LibraryContext _context; // ch? ð? l?y Categories cho dropdown
        public BookController(IBookRepository repo, LibraryContext context)
        {
            _repo = repo;
            _context = context;
        }

        // GET: /Book
        public async Task<IActionResult> Index()
        {
            var data = await _repo.GetAllAsync();
            return View(data);
        }

        // GET: /Book/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: /Book/GetByCategory/3
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var data = await _repo.GetByCategoryAsync(categoryId);
            ViewBag.Category = await _context.Categories.FindAsync(categoryId);
            return View("Index", data);
        }

        // GET: /Book/Create
        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "CategoryName");
            return View();
        }

        // POST: /Book/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,ISBN,PublishedYear,Price,CategoryId")] Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "CategoryName", book.CategoryId);
                return View(book);
            }
            await _repo.InsertAsync(book);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Book/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return NotFound();
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "CategoryName", book.CategoryId);
            return View(book);
        }

        // POST: /Book/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,ISBN,PublishedYear,Price,CategoryId")] Book book)
        {
            if (id != book.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "CategoryName", book.CategoryId);
                return View(book);
            }
            await _repo.UpdateAsync(book);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Book/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
