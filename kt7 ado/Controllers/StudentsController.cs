using kt7_ado.Models.Students;
using kt7_ado.Services.Students;
using Microsoft.AspNetCore.Mvc;

namespace kt7_ado.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController : ControllerBase
{
    private readonly StudentStore _store;

    public StudentsController(StudentStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<Student>> GetAll()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById([FromRoute] int id)
    {
        if (!_store.TryGet(id, out var student) || student is null)
            return NotFound();
        return Ok(student);
    }

    [HttpPost]
    public ActionResult<Student> Create([FromBody] CreateStudentRequest request)
    {
        var error = Validate(request.FullName, request.Age, request.Group);
        if (error is not null)
            return BadRequest(new { error });

        var created = _store.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Student> Update([FromRoute] int id, [FromBody] UpdateStudentRequest request)
    {
        var error = Validate(request.FullName, request.Age, request.Group);
        if (error is not null)
            return BadRequest(new { error });

        if (!_store.Update(id, request, out var updated) || updated is null)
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

    private static string? Validate(string fullName, int age, string group)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "FullName is required.";
        if (age <= 0)
            return "Age must be greater than 0.";
        if (string.IsNullOrWhiteSpace(group))
            return "Group is required.";
        return null;
    }
}

