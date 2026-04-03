namespace kt7_ado.Models.Tms;

public sealed record CreateTaskRequest(string Title, string Description);

public sealed record UpdateTaskStatusRequest(TaskItemStatus Status);

