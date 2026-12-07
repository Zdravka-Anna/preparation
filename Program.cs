using System;
using System.Linq;

using ConsoleApp12;


Console.OutputEncoding = System.Text.Encoding.UTF8;
using var db = new AppDbContext();

var allLoans = db.loans.ToList();
var allBooks = db.books.ToList();
var allAuthors = db.authors.ToList();

void task1 (string genre, decimal maxPrice)
{
    var list = allBooks.Where(p=>p.genre == genre && p.price <= maxPrice)
.OrderByDescending(p=>p.year)
.ToList();

    Console.WriteLine("Task 1\n");
    foreach (var item in list)
    {
        Console.WriteLine($"{item.title} ({item.year}) - {item.price} grn\n");
    }
}
task1("Антиутопія", 350m);

void task2()
{
    var list = allLoans.Where(p => p.return_date == null)
        .Join(allBooks,
        loan => loan.book_id,
        book => book.id,
        (loan,book) => new
        {
            book.title,
            loan.reader,
            loan.loan_date
        }
        ).ToList();
    Console.WriteLine("Task 2\n");
    foreach(var item in list)
    {
        Console.WriteLine($"{item.title} — {item.reader} (взято {item.loan_date})");
    }
}