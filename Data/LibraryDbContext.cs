using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<BookItem> BookItems { get; set; } = null!;
    public DbSet<BorrowTicket> BorrowTickets { get; set; } = null!;
    public DbSet<BorrowTicketDetail> BorrowTicketDetails { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Table-per-Hierarchy (TPH) for Books
        modelBuilder.Entity<Book>()
            .HasDiscriminator<string>("BookType")
            .HasValue<PrintedBook>("PrintedBook")
            .HasValue<EBook>("EBook")
            .HasValue<Magazine>("Magazine");
    }
}
