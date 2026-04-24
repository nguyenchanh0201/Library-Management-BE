using backend.Data;
using backend.Factories;
using backend.Models;
using backend.Observers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace backend.Services;

// Singleton Pattern applied here
public class LibraryManager
{
    private static LibraryManager? _instance;
    private static readonly object _lock = new object();
    
    public ISubject Notifier { get; private set; }
    
    // Private constructor restricts instantiation from other classes
    private LibraryManager()
    {
        Notifier = new NotificationManager();
        // Observers can be attached externally
    }

    // Static method that acts as a factory for the singleton instance
    public static LibraryManager Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new LibraryManager();
                }
                return _instance;
            }
        }
    }

    // Nghiệp vụ mượn sách
    public void BorrowBooks(LibraryDbContext dbContext, int userId, List<int> bookIds, DateTime dueDate)
    {
        var books = dbContext.Books.Where(b => bookIds.Contains(b.Id)).ToList();
        if (!books.Any()) throw new Exception("Books not found.");

        var ticket = new BorrowTicket
        {
            UserId = userId,
            BorrowDate = DateTime.UtcNow,
            DueDate = dueDate.ToUniversalTime(),
            Status = "Pending"
        };
        
        foreach (var book in books)
        {
            var availableItem = dbContext.BookItems.FirstOrDefault(i => i.BookId == book.Id && i.Status == "Available");
            if (availableItem == null) throw new Exception($"Sách '{book.Title}' đã hết trong kho.");
            
            availableItem.Status = "Borrowed";
            
            ticket.Details.Add(new BorrowTicketDetail
            {
                BookItemId = availableItem.Id
            });

            // Low stock warning (e.g., <= 2)
            var availableCount = dbContext.BookItems.Count(i => i.BookId == book.Id && i.Status == "Available");
            if (availableCount <= 2)
            {
                Notifier.Notify($"LOW STOCK WARNING: '{book.Title}' has only {availableCount} copies left!");
            }
        }
        
        dbContext.BorrowTickets.Add(ticket);
        dbContext.SaveChanges();

        Notifier.Notify($"User {userId} requested to borrow {books.Count} books. Pending admin approval.");
    }

    public void ApproveTicket(LibraryDbContext dbContext, int ticketId)
    {
        var ticket = dbContext.BorrowTickets.Find(ticketId);
        if (ticket == null) throw new Exception("Ticket not found.");
        if (ticket.Status != "Pending") throw new Exception("Only pending tickets can be approved.");

        ticket.Status = "Approved";
        dbContext.SaveChanges();
        Notifier.Notify($"Borrow ticket {ticketId} has been approved.", ticket.UserId);
    }

    public void RejectTicket(LibraryDbContext dbContext, int ticketId)
    {
        var ticket = dbContext.BorrowTickets.Include(t => t.Details).ThenInclude(d => d.BookItem).FirstOrDefault(t => t.Id == ticketId);
        if (ticket == null) throw new Exception("Ticket not found.");
        if (ticket.Status != "Pending") throw new Exception("Only pending tickets can be rejected.");

        ticket.Status = "Rejected";
        foreach (var detail in ticket.Details)
        {
            if (detail.BookItem != null)
                detail.BookItem.Status = "Available";
        }
        dbContext.SaveChanges();
        Notifier.Notify($"Borrow ticket {ticketId} has been rejected.", ticket.UserId);
    }

    public void MarkAsBorrowing(LibraryDbContext dbContext, int ticketId)
    {
        var ticket = dbContext.BorrowTickets.Find(ticketId);
        if (ticket == null) throw new Exception("Ticket not found.");
        if (ticket.Status != "Approved") throw new Exception("Only approved tickets can be marked as borrowing.");

        ticket.Status = "Borrowing";
        dbContext.SaveChanges();
        Notifier.Notify($"Borrow ticket {ticketId} is now borrowing.", ticket.UserId);
    }

    // Nghiệp vụ trả sách
    public void ReturnBook(LibraryDbContext dbContext, int ticketId)
    {
        var ticket = dbContext.BorrowTickets.Include(t => t.Details).ThenInclude(d => d.BookItem).FirstOrDefault(t => t.Id == ticketId);
        if (ticket == null) throw new Exception("Ticket not found.");

        ticket.Status = "Returned";
        ticket.ReturnDate = DateTime.UtcNow;
        foreach (var detail in ticket.Details)
        {
            if (detail.BookItem != null)
                detail.BookItem.Status = "Available";
        }
        dbContext.SaveChanges();

        Notifier.Notify($"Borrow ticket {ticketId} has been returned.", ticket.UserId);
    }
}
