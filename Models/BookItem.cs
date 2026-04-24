namespace backend.Models;

public class BookItem
{
    public int Id { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string Status { get; set; } = "Available"; // Available, Borrowed, Lost
    
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
}
