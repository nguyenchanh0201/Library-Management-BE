using backend.Data;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace backend.Controllers;

public class BorrowRequestDto
{
    public int UserId { get; set; }
    public List<int> BookIds { get; set; } = new List<int>();
    public DateTime DueDate { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class BorrowController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BorrowController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult BorrowBooks([FromBody] BorrowRequestDto request)
    {
        try
        {
            var user = _context.Users.Find(request.UserId);
            if (user == null) return NotFound("User not found.");
            
            if (string.IsNullOrEmpty(user.PhoneNumber) || !System.Text.RegularExpressions.Regex.IsMatch(user.PhoneNumber, @"^(0[3|5|7|8|9])+([0-9]{8})$"))
            {
                return BadRequest("You must update your profile with a valid Vietnamese phone number before borrowing.");
            }

            LibraryManager.Instance.BorrowBooks(_context, request.UserId, request.BookIds, request.DueDate);
            return Ok("Books borrow request submitted successfully.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("return/{ticketId}")]
    public IActionResult ReturnBook(int ticketId)
    {
        try
        {
            LibraryManager.Instance.ReturnBook(_context, ticketId);
            return Ok("Ticket marked as returned.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/approve")]
    public IActionResult ApproveTicket(int id)
    {
        try
        {
            LibraryManager.Instance.ApproveTicket(_context, id);
            return Ok("Ticket approved.");
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("{id}/reject")]
    public IActionResult RejectTicket(int id)
    {
        try
        {
            LibraryManager.Instance.RejectTicket(_context, id);
            return Ok("Ticket rejected.");
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("{id}/mark-borrowing")]
    public IActionResult MarkAsBorrowing(int id)
    {
        try
        {
            LibraryManager.Instance.MarkAsBorrowing(_context, id);
            return Ok("Ticket marked as borrowing.");
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
    
    [HttpGet]
    public IActionResult GetTickets()
    {
        return Ok(_context.BorrowTickets.Include(t => t.Details).ThenInclude(d => d.BookItem).ThenInclude(i => i.Book).Include(t => t.User).ToList());
    }

    [HttpGet("user/{userId}")]
    public IActionResult GetUserTickets(int userId)
    {
        var tickets = _context.BorrowTickets
            .Include(t => t.Details)
                .ThenInclude(d => d.BookItem)
                    .ThenInclude(i => i.Book)
            .Include(t => t.User)
            .Where(t => t.UserId == userId)
            .ToList();
        return Ok(tickets);
    }

    [HttpGet("{ticketId}/export")]
    public IActionResult ExportTicketPdf(int ticketId)
    {
        var ticket = _context.BorrowTickets
            .Include(t => t.Details)
                .ThenInclude(d => d.BookItem)
                    .ThenInclude(i => i.Book)
            .Include(t => t.User)
            .FirstOrDefault(t => t.Id == ticketId);

        if (ticket == null) return NotFound("Ticket not found.");

        var context = new backend.Strategies.ExportContext(new backend.Strategies.PdfExportStrategy());
        var (data, contentType, fileName) = context.ExecuteExport(ticket, $"Ticket_{ticketId}");

        return File(data, contentType, fileName);
    }
}
