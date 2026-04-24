using System.Collections.Generic;

namespace backend.Observers;

public class NotificationManager : ISubject
{
    private readonly List<IObserver> _observers = new List<IObserver>();

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(string message, int? userId = null)
    {
        foreach (var observer in _observers)
        {
            observer.Update(message, userId);
        }
    }
}
