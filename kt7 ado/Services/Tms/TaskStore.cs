using System.Collections.Concurrent;
using System.Threading;
using kt7_ado.Models.Tms;

namespace kt7_ado.Services.Tms;

public sealed class TaskStore
{
    private readonly ConcurrentDictionary<int, TaskItem> _tasks = new();
    private int _nextId = 0;

    public IReadOnlyCollection<TaskItem> GetAll(TaskItemStatus? status = null)
    {
        var values = _tasks.Values.AsEnumerable();
        if (status is not null)
            values = values.Where(t => t.Status == status.Value);
        return values.OrderBy(t => t.Id).ToArray();
    }

    public bool TryGet(int id, out TaskItem? task) => _tasks.TryGetValue(id, out task);

    public TaskItem Create(CreateTaskRequest request)
    {
        var id = Interlocked.Increment(ref _nextId);
        var task = new TaskItem
        {
            Id = id,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = TaskItemStatus.New,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _tasks[id] = task;
        return task;
    }

    public bool UpdateStatus(int id, TaskItemStatus status, out TaskItem? updated)
    {
        updated = null;
        if (!_tasks.TryGetValue(id, out var existing))
            return false;

        var copy = new TaskItem
        {
            Id = existing.Id,
            Title = existing.Title,
            Description = existing.Description,
            Status = status,
            CreatedAt = existing.CreatedAt
        };

        _tasks[id] = copy;
        updated = copy;
        return true;
    }

    public bool Delete(int id) => _tasks.TryRemove(id, out _);
}

