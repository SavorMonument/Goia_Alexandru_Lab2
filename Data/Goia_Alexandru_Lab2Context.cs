using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Goia_Alexandru_Lab2.Models;

namespace Goia_Alexandru_Lab2.Data
{
    public class Goia_Alexandru_Lab2Context : DbContext
    {
        public Goia_Alexandru_Lab2Context (DbContextOptions<Goia_Alexandru_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Goia_Alexandru_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Goia_Alexandru_Lab2.Models.Category> Category { get; set; } = default!;
    }
}
