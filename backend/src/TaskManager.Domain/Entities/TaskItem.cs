using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

/// <summary>A unit of work that can be categorized, prioritized and assigned to a user.</summary>
public class TaskItem
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskItemStatus Status { get; private set; } = TaskItemStatus.Pending;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDateUtc { get; set; }

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }

    public Guid? AssignedToUserId { get; set; }

    public User? AssignedToUser { get; set; }

    public Guid CreatedByUserId { get; set; }

    public User? CreatedByUser { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public DateTime? CompletedAtUtc { get; private set; }

    /// <summary>
    /// Changes the status and keeps <see cref="CompletedAtUtc"/> consistent with it.
    /// </summary>
    public void SetStatus(TaskItemStatus status, DateTime nowUtc)
    {
        if (Status == status)
        {
            return;
        }

        Status = status;
        CompletedAtUtc = status == TaskItemStatus.Completed ? nowUtc : null;
    }
}
