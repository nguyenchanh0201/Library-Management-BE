namespace backend.Observers;

public interface IObserver
{
    void Update(string message, int? userId = null);
}
