using System;
using System.Collections.Generic;

namespace backend.Models;

public class BorrowTicket
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(14);
    public DateTime? ReturnDate { get; set; }
    
    public string Status { get; set; } = "Pending"; // Pending (Admin has to confirm), Borrowed, Returned, Overdue

    public ICollection<BorrowTicketDetail> Details { get; set; } = new List<BorrowTicketDetail>();
}
