using System;

namespace backend.Models;

public abstract class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string BookType { get; set; } = string.Empty;
    public ICollection<BookItem> Items { get; set; } = new List<BookItem>();
}

public class PrintedBook : Book
{
    public PrintedBook() { BookType = "PrintedBook"; }
}

public class EBook : Book
{
    public EBook() { BookType = "EBook"; }
    public string DownloadUrl { get; set; } = string.Empty;
    public double FileSizeMB { get; set; }
}

public class Magazine : Book
{
    public Magazine() { BookType = "Magazine"; }
    public int IssueNumber { get; set; }
}
