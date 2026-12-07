using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    public class AppDbContext : DbContext
    {
        public DbSet<Author> authors { get; set; }
        public DbSet<Book> books { get; set; }
        public DbSet<Loan> loans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseNpgsql("Host=localhost;Port=5432;Database=library_db;Username=postgres;Password=13092006;");
    }
    public class Author
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; } = "";
        public string country { get; set; } = ""; // виправлено з contry на country
    }

    public class Book
    {
        [Key]
        public int id { get; set; }
        public string title { get; set; } = "";
        public int author_id { get; set; }
        public short year { get; set; }
        public decimal price { get; set; }
        public string genre { get; set; } = "";

    }

    public class Loan
    {
        [Key]
        public int id { get; set; }
        public int book_id { get; set; }
        public string reader { get; set; } = "";
        public DateOnly loan_date { get; set; }
        public DateOnly? return_date { get; set; } // виправлено назву на return_date і додано '?' для NULL
    }
}
