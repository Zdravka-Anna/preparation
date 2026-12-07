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

    void task3 (string name, short minYear)
    {
        var list = allAuthors.Join(allBooks,
            author => author.id,
            book => book.author_id,
            (author, book) => new
            {
                author.name,
                book.title,
                book.year

            }).Where(p=>p.name == name && p.year > minYear).OrderBy(p=>p.title).ToList();
        Console.WriteLine("Task 3\n");
        foreach (var item in list)
        {
            Console.WriteLine($"{item.title} — {item.name}, {item.year})");
        }
    }
}

void task4(string country)
{
    var list = allAuthors.Join(allBooks,
        author=>author.id,
        book => book.author_id,
        (author,book) => new
        {
            author.name,
            book.price
        })
        .GroupBy(x => x.name)             // 3. Групуємо по імені автора
        .Select(g => new                  // 4. Рахуємо статистику по кожній групі g
        {
            name = g.Key,                 // g.Key — це те, по чому групували (ім'я автора)
            count = g.Count(),            // кількість елементів у групі
            avgPrice = g.Average(x => x.price) // середня ціна по групі
        })
        .ToList();

    Console.WriteLine("Task 4\n");
    foreach (var item in list)
    {
        Console.WriteLine($"{item.name}: книг — {item.count}, середня ціна — {item.avgPrice:F2} грн");
    }
}