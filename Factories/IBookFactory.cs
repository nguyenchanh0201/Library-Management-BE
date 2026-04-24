namespace backend.Factories;

using backend.Models;

public interface IBookFactory
{
    Book CreateBook(string type, string title, string author, string isbn);
}
