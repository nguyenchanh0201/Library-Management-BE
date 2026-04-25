using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StatsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public StatsController(LibraryDbContext context)
    {
        _context = context;
    }

    private IQueryable<BorrowTicket> ApplyTimeFilter(IQueryable<BorrowTicket> query, string filter)
    {
        var now = System.DateTime.UtcNow;
        if (filter == "day") return query.Where(t => t.BorrowDate >= now.Date && t.BorrowDate < now.Date.AddDays(1));
        if (filter == "month") return query.Where(t => t.BorrowDate >= new System.DateTime(now.Year, now.Month, 1, 0, 0, 0, System.DateTimeKind.Utc));
        if (filter == "year") return query.Where(t => t.BorrowDate >= new System.DateTime(now.Year, 1, 1, 0, 0, 0, System.DateTimeKind.Utc));
        return query;
    }

    [HttpGet("popular")]
    public IActionResult GetPopularBooks([FromQuery] string filter = "all")
    {
        var query = _context.BorrowTicketDetails
            .Include(d => d.Ticket)
            .Include(d => d.BookItem)
                .ThenInclude(i => i.Book)
            .AsQueryable();

        var now = System.DateTime.UtcNow;
        if (filter == "day") query = query.Where(d => d.Ticket.BorrowDate >= now.Date && d.Ticket.BorrowDate < now.Date.AddDays(1));
        else if (filter == "month") query = query.Where(d => d.Ticket.BorrowDate >= new System.DateTime(now.Year, now.Month, 1, 0, 0, 0, System.DateTimeKind.Utc));
        else if (filter == "year") query = query.Where(d => d.Ticket.BorrowDate >= new System.DateTime(now.Year, 1, 1, 0, 0, 0, System.DateTimeKind.Utc));

        var popular = query
            .GroupBy(d => d.BookItem.Book.Title)
            .Select(g => new { name = g.Key, borrows = g.Count() })
            .OrderByDescending(x => x.borrows)
            .Take(5)
            .ToList();

        return Ok(popular);
    }

    [HttpGet("borrowing-users")]
    public IActionResult GetBorrowingUsers([FromQuery] string filter = "all")
    {
        var query = _context.BorrowTickets.Include(t => t.User).Where(t => t.Status == "Borrowing");
        var stats = ApplyTimeFilter(query, filter)
            .GroupBy(t => t.User.Username)
            .Select(g => new { name = g.Key, active = g.Count() })
            .OrderByDescending(x => x.active)
            .Take(5)
            .ToList();
        return Ok(stats);
    }

    [HttpGet("top-borrowers")]
    public IActionResult GetTopBorrowers([FromQuery] string filter = "all")
    {
        var query = _context.BorrowTickets.Include(t => t.User).AsQueryable();
        var stats = ApplyTimeFilter(query, filter)
            .GroupBy(t => t.User.Username)
            .Select(g => new { name = g.Key, borrows = g.Count() })
            .OrderByDescending(x => x.borrows)
            .Take(5)
            .ToList();
        return Ok(stats);
    }

    [HttpGet("late-returners")]
    public IActionResult GetLateReturners([FromQuery] string filter = "all")
    {
        var now = System.DateTime.UtcNow;
        var query = _context.BorrowTickets.Include(t => t.User)
            .Where(t => (t.ReturnDate != null && t.ReturnDate > t.DueDate) || (t.Status == "Borrowing" && now > t.DueDate));
        var stats = ApplyTimeFilter(query, filter)
            .GroupBy(t => t.User.Username)
            .Select(g => new { name = g.Key, late = g.Count() })
            .OrderByDescending(x => x.late)
            .Take(5)
            .ToList();
        return Ok(stats);
    }
}
