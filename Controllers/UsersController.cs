using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public UsersController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(_context.Users.Select(u => new { u.Id, u.Username, u.Role, u.FullName, u.Email, u.PhoneNumber }).ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetProfile(int id)
    {
        var user = _context.Users.Select(u => new { u.Id, u.Username, u.Role, u.FullName, u.Email, u.PhoneNumber }).FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateProfile(int id, [FromBody] User updatedUser)
    {
        var user = _context.Users.Find(id);
        if (user == null) return NotFound();

        user.FullName = updatedUser.FullName;
        user.Email = updatedUser.Email;
        user.PhoneNumber = updatedUser.PhoneNumber;

        _context.SaveChanges();
        return Ok("Profile updated successfully.");
    }
}
