namespace kt7_ado.Models.Booking;

public enum ResourceType
{
    HotelRoom = 0,
    FlightSeat = 1,
    RestaurantTable = 2
}

public sealed class Booking
{
    public int Id { get; set; }
    public ResourceType ResourceType { get; set; }
    public string ResourceId { get; set; } = "";
    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed record CreateBookingRequest(
    ResourceType ResourceType,
    string ResourceId,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt
);

public sealed record UpdateBookingRequest(
    ResourceType ResourceType,
    string ResourceId,
    DateTimeOffset StartAt,
    DateTimeOffset EndAt
);

