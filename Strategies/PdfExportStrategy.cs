using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using backend.Models;

namespace backend.Strategies;

public class PdfExportStrategy : IExportStrategy
{
    public string ContentType => "application/pdf";
    public string FileExtension => "pdf";

    public PdfExportStrategy()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Export(object data)
    {
        if (data is BorrowTicket ticket)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));
                    
                    page.Header().Element(ComposeHeader);
                    
                    page.Content().Element(ComposeContent);
                        
                    page.Footer().Element(ComposeFooter);

                    void ComposeHeader(IContainer container)
                    {
                        container.Row(row =>
                        {
                            row.RelativeItem().Column(column =>
                            {
                                column.Item().Text($"LIBRARY BORROW TICKET").SemiBold().FontSize(24).FontColor(Colors.Blue.Darken2);
                                column.Item().Text($"Ticket #{ticket.Id}").FontSize(14).FontColor(Colors.Grey.Medium);
                                column.Item().Text($"Date Issued: {ticket.BorrowDate:dd MMM yyyy}").FontSize(10).FontColor(Colors.Grey.Medium);
                            });
                        });
                    }

                    void ComposeContent(IContainer container)
                    {
                        container.PaddingVertical(1, Unit.Centimetre).Column(column =>
                        {
                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Component(new AddressComponent("Borrower Details", ticket.User));
                                row.RelativeItem().Component(new TicketInfoComponent(ticket));
                            });

                            column.Item().PaddingTop(25).Text("Borrowed Books").SemiBold().FontSize(14);
                            column.Item().PaddingTop(5).Element(ComposeTable);
                        });
                    }

                    void ComposeTable(IContainer container)
                    {
                        container.Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(30);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                            });
                            
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("#");
                                header.Cell().Element(CellStyle).Text("Book Title");
                                header.Cell().Element(CellStyle).Text("Barcode");
                                
                                IContainer CellStyle(IContainer c) => c.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                            });

                            var index = 1;
                            foreach (var detail in ticket.Details)
                            {
                                var bookTitle = detail.BookItem?.Book?.Title ?? "Unknown Book";
                                var barcode = detail.BookItem?.Barcode ?? "Unknown Barcode";
                                
                                table.Cell().Element(CellStyle).Text(index.ToString());
                                table.Cell().Element(CellStyle).Text(bookTitle);
                                table.Cell().Element(CellStyle).Text(barcode);
                                
                                IContainer CellStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                index++;
                            }
                        });
                    }

                    void ComposeFooter(IContainer container)
                    {
                        container.AlignCenter().Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                            x.Span(" of ");
                            x.TotalPages();
                        });
                    }
                });
            });

            return document.GeneratePdf();
        }

        return Array.Empty<byte>();
    }
}

public class AddressComponent : IComponent
{
    private string Title { get; }
    private User User { get; }

    public AddressComponent(string title, User user)
    {
        Title = title;
        User = user;
    }

    public void Compose(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(2);
            column.Item().Text(Title).SemiBold().FontSize(12);
            if (User != null)
            {
                column.Item().Text($"Name: {User.FullName ?? User.Username}");
                column.Item().Text($"Phone: {User.PhoneNumber}");
                column.Item().Text($"Email: {User.Email}");
            }
            else
            {
                column.Item().Text("User details not found.");
            }
        });
    }
}

public class TicketInfoComponent : IComponent
{
    private BorrowTicket Ticket { get; }

    public TicketInfoComponent(BorrowTicket ticket)
    {
        Ticket = ticket;
    }

    public void Compose(IContainer container)
    {
        container.Column(column =>
        {
            column.Spacing(2);
            column.Item().Text("Ticket Info").SemiBold().FontSize(12);
            column.Item().Text($"Status: {Ticket.Status}");
            column.Item().Text($"Borrow Date: {Ticket.BorrowDate:dd MMM yyyy}");
            column.Item().Text($"Due Date: {Ticket.DueDate:dd MMM yyyy}");
            if (Ticket.ReturnDate.HasValue)
            {
                column.Item().Text($"Returned On: {Ticket.ReturnDate.Value:dd MMM yyyy}");
            }
        });
    }
}
