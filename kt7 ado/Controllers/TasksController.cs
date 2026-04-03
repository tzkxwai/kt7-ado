using kt7_ado.Models.Tms;
using kt7_ado.Services.Tms;
using Microsoft.AspNetCore.Mvc;

namespace kt7_ado.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly TaskStore _store;

    public TasksController(TaskStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<TaskItem>> GetAll([FromQuery] TaskItemStatus? status = null)
    {
        return Ok(_store.GetAll(status));
    }

    [HttpGet("{id:int}")]
    public ActionResult<TaskItem> GetById([FromRoute] int id)
    {
        if (!_store.TryGet(id, out var task) || task is null)
            return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create([FromBody] CreateTaskRequest request)
    {
        var error = ValidateCreate(request);
        if (error is not null)
            return BadRequest(new { error });

        var created = _store.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<TaskItem> UpdateStatus([FromRoute] int id, [FromBody] UpdateTaskStatusRequest request)
    {
        if (!_store.UpdateStatus(id, request.Status, out var updated) || updated is null)
            return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        if (!_store.Delete(id))
            return NotFound();
        return NoContent();
    }

    private static string? ValidateCreate(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return "Title is required.";
        if (string.IsNullOrWhiteSpace(request.Description))
            return "Description is required.";
        return null;
    }
}

