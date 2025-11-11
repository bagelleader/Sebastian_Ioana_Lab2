using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Models;

namespace Sebastian_Ioana_Lab2.Data
{
    public class Sebastian_Ioana_Lab2Context : DbContext
    {
        public Sebastian_Ioana_Lab2Context (DbContextOptions<Sebastian_Ioana_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Sebastian_Ioana_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Sebastian_Ioana_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Sebastian_Ioana_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Sebastian_Ioana_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Sebastian_Ioana_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;

    }
}
