namespace TaskManager.Domain.Entities;

/// <summary>A category used to group tasks (e.g. Work, Personal).</summary>
public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
