using LibraryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        { }

        public DbSet<LibraryService.Domain.Entities.Library> Libraries { get; set; }
        public DbSet<LibraryService.Domain.Entities.Book> Books { get; set; }
    }
}
