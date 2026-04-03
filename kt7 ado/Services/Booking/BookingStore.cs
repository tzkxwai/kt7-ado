using System.Collections.Concurrent;
using System.Threading;
using kt7_ado.Models.Booking;

namespace kt7_ado.Services.Bookings;

public sealed class BookingStore
{
    private readonly ConcurrentDictionary<int, kt7_ado.Models.Booking.Booking> _bookings = new();
    private int _nextId = 0;

    private readonly IReadOnlyDictionary<ResourceType, string[]> _resources =
        new Dictionary<ResourceType, string[]>
        {
            [ResourceType.HotelRoom] = ["101", "102", "201", "202"],
            [ResourceType.FlightSeat] = ["1A", "1B", "2A", "2B"],
            [ResourceType.RestaurantTable] = ["T1", "T2", "T3", "T4"]
        };

    public IReadOnlyCollection<kt7_ado.Models.Booking.Booking> GetAll() => _bookings.Values.OrderBy(b => b.Id).ToArray();

    public bool TryGet(int id, out kt7_ado.Models.Booking.Booking? booking) => _bookings.TryGetValue(id, out booking);

    public bool IsKnownResource(ResourceType type, string resourceId)
        => _resources.TryGetValue(type, out var ids) && ids.Contains(resourceId, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> GetAllResources(ResourceType type)
        => _resources.TryGetValue(type, out var ids) ? ids : [];

    public IReadOnlyCollection<string> GetAvailableResources(ResourceType type, DateTimeOffset from, DateTimeOffset to)
    {
        if (!_resources.TryGetValue(type, out var ids))
            return [];

        var busy = _bookings.Values
            .Where(b => b.ResourceType == type && Overlaps(b.StartAt, b.EndAt, from, to))
            .Select(b => b.ResourceId)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return ids.Where(id => !busy.Contains(id)).OrderBy(x => x).ToArray();
    }

    public bool Create(CreateBookingRequest request, out Booking? created, out string? error)
    {
        created = null;
        error = ValidateWindow(request.StartAt, request.EndAt);
        if (error is not null)
            return false;

        if (!IsKnownResource(request.ResourceType, request.ResourceId))
        {
            error = "Unknown resource.";
            return false;
        }

        if (HasConflict(request.ResourceType, request.ResourceId, request.StartAt, request.EndAt, excludeBookingId: null))
        {
            error = "Resource is already booked for the selected time window.";
            return false;
        }

        var id = Interlocked.Increment(ref _nextId);
        var booking = new kt7_ado.Models.Booking.Booking
        {
            Id = id,
            ResourceType = request.ResourceType,
            ResourceId = request.ResourceId.Trim(),
            StartAt = request.StartAt,
            EndAt = request.EndAt,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _bookings[id] = booking;
        created = booking;
        return true;
    }

    public bool Update(int id, UpdateBookingRequest request, out Booking? updated, out string? error)
    {
        updated = null;
        error = ValidateWindow(request.StartAt, request.EndAt);
        if (error is not null)
            return false;

        if (!_bookings.TryGetValue(id, out var existing))
        {
            error = "Not found.";
            return false;
        }

        if (!IsKnownResource(request.ResourceType, request.ResourceId))
        {
            error = "Unknown resource.";
            return false;
        }

        if (HasConflict(request.ResourceType, request.ResourceId, request.StartAt, request.EndAt, excludeBookingId: id))
        {
            error = "Resource is already booked for the selected time window.";
            return false;
        }

        var copy = new kt7_ado.Models.Booking.Booking
        {
            Id = existing.Id,
            ResourceType = request.ResourceType,
            ResourceId = request.ResourceId.Trim(),
            StartAt = request.StartAt,
            EndAt = request.EndAt,
            CreatedAt = existing.CreatedAt
        };

        _bookings[id] = copy;
        updated = copy;
        return true;
    }

    public bool Delete(int id) => _bookings.TryRemove(id, out _);

    private bool HasConflict(
        ResourceType type,
        string resourceId,
        DateTimeOffset start,
        DateTimeOffset end,
        int? excludeBookingId)
    {
        foreach (var b in _bookings.Values)
        {
            if (excludeBookingId is not null && b.Id == excludeBookingId.Value)
                continue;
            if (b.ResourceType != type)
                continue;
            if (!string.Equals(b.ResourceId, resourceId, StringComparison.OrdinalIgnoreCase))
                continue;
            if (Overlaps(b.StartAt, b.EndAt, start, end))
                return true;
        }

        return false;
    }

    private static bool Overlaps(DateTimeOffset aStart, DateTimeOffset aEnd, DateTimeOffset bStart, DateTimeOffset bEnd)
        => aStart < bEnd && bStart < aEnd;

    private static string? ValidateWindow(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
            return "EndAt must be greater than StartAt.";
        return null;
    }
}

