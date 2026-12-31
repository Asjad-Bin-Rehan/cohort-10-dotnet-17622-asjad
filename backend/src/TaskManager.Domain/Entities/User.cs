using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>A registered user of the application.</summary>
public class User
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    /// <summary>Normalized (trimmed, lower-case) email address. Unique.</summary>
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();

    public ICollection<TaskItem> CreatedTasks { get; set; } = new List<TaskItem>();
}
