using backend.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public static class DataSeeder
{
    public static void Initialize(LibraryDbContext context)
    {
        // Fix corrupted data from previous seeder run
        context.Database.ExecuteSqlRaw("DELETE FROM \"Books\" WHERE \"BookType\" = '' OR \"BookType\" IS NULL;");

        // Kiểm tra xem đã có admin chưa
        if (!context.Users.Any(u => u.Role == "Admin"))
        {
            var admin = new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin",
                FullName = "System Admin",
                Email = "admin@lib.com",
                PhoneNumber = "0123456789"
            };
            context.Users.Add(admin);
        }

        if (!context.Books.Any())
        {
            var books = new Book[]
            {
                new PrintedBook { Title = "C# in Depth", Author = "Jon Skeet", ISBN = "9781617294532" },
                new PrintedBook { Title = "Clean Architecture", Author = "Robert C. Martin", ISBN = "9780134494166" },
                new EBook { Title = "Pro ASP.NET Core 6", Author = "Adam Freeman", ISBN = "9781484279564", FileSizeMB = 15.5 },
                new EBook { Title = "Domain-Driven Design", Author = "Eric Evans", ISBN = "9780321125217", FileSizeMB = 5.2 },
                new Magazine { Title = "Wired", Author = "Conde Nast", ISBN = "1059-1028", IssueNumber = 2024 },
                new Magazine { Title = "Time", Author = "Time USA", ISBN = "0040-781X", IssueNumber = 203 },
                new PrintedBook { Title = "Design Patterns", Author = "Erich Gamma", ISBN = "9780201633610" },
                new EBook { Title = "Refactoring", Author = "Martin Fowler", ISBN = "9780134757599", FileSizeMB = 8.1 },
                new PrintedBook { Title = "The Pragmatic Programmer", Author = "David Thomas", ISBN = "9780135957059" },
                new EBook { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", FileSizeMB = 6.4 },
                
                // Add more books
                new PrintedBook { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen", ISBN = "9780262033848" },
                new PrintedBook { Title = "Cracking the Coding Interview", Author = "Gayle Laakmann McDowell", ISBN = "9780984782857" },
                new EBook { Title = "You Don't Know JS", Author = "Kyle Simpson", ISBN = "9781491904244", FileSizeMB = 2.5 },
                new Magazine { Title = "National Geographic", Author = "National Geographic Partners", ISBN = "0027-9358", IssueNumber = 12023 },
                new Magazine { Title = "The Economist", Author = "The Economist Group", ISBN = "0013-0613", IssueNumber = 502024 },
                new PrintedBook { Title = "Code Complete", Author = "Steve McConnell", ISBN = "9780735619678" },
                new EBook { Title = "Head First Design Patterns", Author = "Eric Freeman", ISBN = "9780596007126", FileSizeMB = 12.3 },
                new PrintedBook { Title = "Structure and Interpretation of Computer Programs", Author = "Harold Abelson", ISBN = "9780262510875" },
                new EBook { Title = "Effective Java", Author = "Joshua Bloch", ISBN = "9780134685991", FileSizeMB = 4.8 },
                new PrintedBook { Title = "The Mythical Man-Month", Author = "Frederick P. Brooks Jr.", ISBN = "9780201835953" },
                new EBook { Title = "Grokking Algorithms", Author = "Aditya Bhargava", ISBN = "9781617292231", FileSizeMB = 10.1 },
                new Magazine { Title = "Vogue", Author = "Conde Nast", ISBN = "0042-8000", IssueNumber = 82024 },
                new Magazine { Title = "Forbes", Author = "Forbes Media", ISBN = "0015-6914", IssueNumber = 42024 },
                new PrintedBook { Title = "Thinking in Java", Author = "Bruce Eckel", ISBN = "9780131872486" },
                new EBook { Title = "Learning Python", Author = "Mark Lutz", ISBN = "9781449355739", FileSizeMB = 20.0 }
            };
            
            foreach (var book in books)
            {
                var numItems = new Random().Next(1, 6); // 1 to 5 items per book
                for (int i = 0; i < numItems; i++)
                {
                    book.Items.Add(new BookItem
                    {
                        Barcode = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                        Status = "Available"
                    });
                }
                context.Books.Add(book);
            }
        }
        
        context.SaveChanges();
    }
}
