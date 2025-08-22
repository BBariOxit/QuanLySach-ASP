using DataLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, CategoryName = "Programming", Description = "Books about programming and software development" },
            new Category { Id = 2, CategoryName = "Fiction", Description = "Fictional literature and novels" },
            new Category { Id = 3, CategoryName = "Science", Description = "Scientific books and research publications" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "C# in Depth", Author = "Jon Skeet", ISBN = "978-1617294532", PublishedYear = 2019, Price = 50, CategoryId = 1 },
            new Book { Id = 2, Title = "ASP.NET Core MVC", Author = "Adam Freeman", ISBN = "978-1484254394", PublishedYear = 2020, Price = 60, CategoryId = 1 },
            new Book { Id = 3, Title = "1984", Author = "George Orwell", ISBN = "978-0452284234", PublishedYear = 1949, Price = 12.50m, CategoryId = 2 },
            new Book { Id = 4, Title = "The Martian", Author = "Andy Weir", ISBN = "978-0553418026", PublishedYear = 2014, Price = 15, CategoryId = 2 },
            new Book { Id = 5, Title = "A Brief History of Time", Author = "Stephen Hawking", ISBN = "978-0553380163", PublishedYear = 1988, Price = 18, CategoryId = 3 },
            new Book { Id = 6, Title = "Cosmos", Author = "Carl Sagan", ISBN = "978-0345331359", PublishedYear = 1980, Price = 20, CategoryId = 3 }
        );
    }
}