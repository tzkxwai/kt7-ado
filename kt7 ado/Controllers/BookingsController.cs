using kt7_ado.Models.Booking;
using kt7_ado.Services.Bookings;
using Microsoft.AspNetCore.Mvc;

namespace kt7_ado.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly BookingStore _store;

    public BookingsController(BookingStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IReadOnlyCollection<Booking>> GetAll()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Booking> GetById([FromRoute] int id)
    {
        if (!_store.TryGet(id, out var booking) || booking is null)
            return NotFound();
        return Ok(booking);
    }

    [HttpGet("resources")]
    public ActionResult<IReadOnlyCollection<string>> GetAvailableResources(
        [FromQuery] ResourceType type,
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to)
    {
        if (to <= from)
            return BadRequest(new { error = "to must be greater than from." });

        return Ok(_store.GetAvailableResources(type, from, to));
    }

    [HttpPost]
    public ActionResult<Booking> Create([FromBody] CreateBookingRequest request)
    {
        if (!_store.Create(request, out var created, out var error) || created is null)
            return BadRequest(new { error });

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Booking> Update([FromRoute] int id, [FromBody] UpdateBookingRequest request)
    {
        if (!_store.Update(id, request, out var updated, out var error) || updated is null)
        {
            if (string.Equals(error, "Not found.", StringComparison.OrdinalIgnoreCase))
                return NotFound();
            return BadRequest(new { error });
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Cancel([FromRoute] int id)
    {
        if (!_store.Delete(id))
            return NotFound();
        return NoContent();
    }
}

