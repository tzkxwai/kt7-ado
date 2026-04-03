namespace kt7_ado.Models.Tms;

public enum TaskItemStatus
{
    New = 0,
    InProgress = 1,
    Done = 2
}

public sealed class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public TaskItemStatus Status { get; set; } = TaskItemStatus.New;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

