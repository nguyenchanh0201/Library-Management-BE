using backend.Data;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotificationsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public NotificationsController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet("admin")]
    public IActionResult GetAdminNotifications()
    {
        return Ok(_context.Notifications.Where(n => n.UserId == null).OrderByDescending(n => n.CreatedAt).ToList());
    }

    [HttpGet("user/{userId}")]
    public IActionResult GetUserNotifications(int userId)
    {
        return Ok(_context.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToList());
    }

    [HttpGet("unread-count")]
    public IActionResult GetUnreadCount([FromQuery] int? userId)
    {
        int count = _context.Notifications.Count(n => n.UserId == userId && !n.IsRead);
        return Ok(new { count });
    }

    [HttpPut("{id}/read")]
    public IActionResult MarkAsRead(int id)
    {
        var notif = _context.Notifications.Find(id);
        if (notif == null) return NotFound();

        notif.IsRead = true;
        _context.SaveChanges();
        return Ok();
    }
}
