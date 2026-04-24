using backend.Data;
using backend.Factories;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

public class CreateBookDto
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int Copies { get; set; } = 1;
}

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BooksController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetBooks([FromQuery] string? search)
    {
        var query = _context.Books.Include(b => b.Items).AsQueryable();
        
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(b => b.Title.ToLower().Contains(search.ToLower()) || b.Author.ToLower().Contains(search.ToLower()));
        }

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetBookById(int id)
    {
        var book = _context.Books.Include(b => b.Items).FirstOrDefault(b => b.Id == id);
        if (book == null) return NotFound("Book not found.");
        return Ok(book);
    }

    [HttpPost]
    // [Authorize(Roles = "Admin")]
    public IActionResult AddBook([FromBody] CreateBookDto dto)
    {
        try
        {
            // Factory Pattern usage
            IBookFactory factory = new BookFactory();
            var book = factory.CreateBook(dto.Type, dto.Title, dto.Author, dto.ISBN);
            
            for (int i = 0; i < dto.Copies; i++)
            {
                book.Items.Add(new BookItem { Barcode = Guid.NewGuid().ToString(), Status = "Available" });
            }
            
            _context.Books.Add(book);
            _context.SaveChanges();

            // Observer Pattern: Notify new book added
            LibraryManager.Instance.Notifier.Notify($"New book added: {book.Title} (Type: {dto.Type}) with {dto.Copies} copies.");

            return Ok(book);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    // [Authorize(Roles = "Admin")]
    public IActionResult DeleteBook(int id)
    {
        var book = _context.Books.Find(id);
        if (book == null) return NotFound();

        _context.Books.Remove(book);
        _context.SaveChanges();
        return Ok();
    }
}
