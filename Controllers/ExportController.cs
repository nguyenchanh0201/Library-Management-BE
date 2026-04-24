using backend.Data;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ExportController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public ExportController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet("books")]
    public IActionResult ExportBooks()
    {
        var books = _context.Books.ToList();
        
        var context = new backend.Strategies.ExportContext(new backend.Strategies.CsvExportStrategy());
        var (data, contentType, fileName) = context.ExecuteExport(books, "books");
        
        return File(data, contentType, fileName);
    }
}
