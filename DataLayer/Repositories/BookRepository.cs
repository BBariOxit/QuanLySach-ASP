using DataLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;

public class BookRepository(LibraryContext context) : IBookRepository
{
    private readonly LibraryContext _context = context;

    public async Task<List<Book>> GetAllAsync()
        => await _context.Books.Include(b => b.Category).ToListAsync();

    public async Task<Book?> GetByIdAsync(int id)
        => await _context.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);

    public async Task<List<Book>> GetByCategoryAsync(int categoryId)
        => await _context.Books.Include(b => b.Category).Where(b => b.CategoryId == categoryId).ToListAsync();

    public async Task<bool> InsertAsync(Book book)
    {
        _context.Books.Add(book);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Books.FindAsync(id);
        if (entity == null) return false;
        _context.Books.Remove(entity);
        return await _context.SaveChangesAsync() > 0;
    }
}