using Microsoft.EntityFrameworkCore;

namespace TaskEvaluation
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Rental> Rentals;

        public DbSet<Book> Books;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("test");
        }
    }
}
