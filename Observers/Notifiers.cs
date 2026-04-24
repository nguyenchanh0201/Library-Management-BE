using System;
using backend.Data;
using backend.Models;
using Microsoft.Extensions.DependencyInjection;

namespace backend.Observers;

public class EmailNotifier : IObserver
{
    public void Update(string message, int? userId = null)
    {
        // Giả lập gửi email thông báo
        Console.WriteLine($"[Email Notifier] Sending Email: {message} to user: {userId}");
    }
}

public class SystemNotifier : IObserver
{
    private readonly IServiceScopeFactory _scopeFactory;

    public SystemNotifier(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void Update(string message, int? userId = null)
    {
        Console.WriteLine($"[System Notifier] Logged: {message} for user: {userId}");
        
        using (var scope = _scopeFactory.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            dbContext.Notifications.Add(new Notification
            {
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false,
                UserId = userId
            });
            dbContext.SaveChanges();
        }
    }
}
