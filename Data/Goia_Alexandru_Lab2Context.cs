using Microsoft.EntityFrameworkCore;

namespace Goia_Alexandru_Lab2.Data
{
    public class Goia_Alexandru_Lab2Context : DbContext
    {
        public Goia_Alexandru_Lab2Context(DbContextOptions<Goia_Alexandru_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Goia_Alexandru_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.BookCategory> BookCategory { get; internal set; }
        public DbSet<Goia_Alexandru_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
