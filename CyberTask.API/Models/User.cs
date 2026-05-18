namespace CyberTask.API.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsOnline { get; set; }
    public DateTime? LastSeenAt { get; set; }

    public ICollection<BoardUser> BoardUsers { get; set; } = [];
    public ICollection<BoardActivity> Activities { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
