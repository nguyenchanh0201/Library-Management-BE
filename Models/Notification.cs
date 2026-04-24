using System;

namespace backend.Models;

public class Notification
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
    
    public int? UserId { get; set; } // Null if it's a global notification (System), otherwise targeted
    public User? User { get; set; }
}
