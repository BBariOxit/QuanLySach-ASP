using DataLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagerMVC_2212345.Controllers
{
    public class CategoryController : Controller
    {
        private readonly LibraryContext _context;
        public CategoryController(LibraryContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            // L?y danh sách category + s? lý?ng sách m?i category
            var data = await _context.Categories
                .Select(c => new CategoryWithCountVM
                {
                    Id = c.Id,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    BookCount = c.Books.Count
                })
                .ToListAsync();

            return View(data);
        }
    }

    public class CategoryWithCountVM
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int BookCount { get; set; }
    }
}