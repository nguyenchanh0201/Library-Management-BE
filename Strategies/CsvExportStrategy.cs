using System.Collections.Generic;
using System.Text;
using backend.Models;

namespace backend.Strategies;

public class CsvExportStrategy : IExportStrategy
{
    public string ContentType => "text/csv";
    public string FileExtension => "csv";

    public byte[] Export(object data)
    {
        var sb = new StringBuilder();

        if (data is IEnumerable<Book> books)
        {
            sb.AppendLine("Id,Title,Author,ISBN,BookType");
            foreach (var book in books)
            {
                sb.AppendLine($"{book.Id},\"{book.Title}\",\"{book.Author}\",\"{book.ISBN}\",{book.BookType}");
            }
        }
        else if (data is IEnumerable<BorrowTicket> tickets)
        {
            sb.AppendLine("Id,UserId,BorrowDate,DueDate,Status");
            foreach (var ticket in tickets)
            {
                sb.AppendLine($"{ticket.Id},{ticket.UserId},{ticket.BorrowDate:yyyy-MM-dd},{ticket.DueDate:yyyy-MM-dd},{ticket.Status}");
            }
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
