namespace backend.Models;

public class BorrowTicketDetail
{
    public int Id { get; set; }
    
    public int BorrowTicketId { get; set; }
    public BorrowTicket Ticket { get; set; } = null!;

    public int BookItemId { get; set; }
    public BookItem BookItem { get; set; } = null!;
}
