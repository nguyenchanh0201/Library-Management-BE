namespace backend.Factories;

using backend.Models;
using System;

public class BookFactory : IBookFactory
{
    public Book CreateBook(string type, string title, string author, string isbn)
    {
        Book book = type.ToLower() switch
        {
            "printedbook" => new PrintedBook(),
            "ebook" => new EBook { DownloadUrl = "", FileSizeMB = 1.0 },
            "magazine" => new Magazine { IssueNumber = 1 },
            _ => throw new ArgumentException("Invalid book type", nameof(type))
        };

        book.Title = title;
        book.Author = author;
        book.ISBN = isbn;
        // The discriminator BookType is handled by EF Core automatically based on the derived class
        return book;
    }
}
