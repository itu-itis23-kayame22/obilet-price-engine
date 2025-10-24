namespace TicketPriceEngine.Models;

public class PriceRequest
{
    public Guid EventId { get; init; }
    public string? SeatClass { get; init; }
    public int Quantity { get; init; } = 1;
    public string? PromoCode { get; init; }
    public DateTime RequestTimeUtc { get; init; }
    public string? Currency { get; init; } = "USD";

    // New fields (optional in query)
    // EventDateUtc: when the event starts (UTC). If not provided, time-based rule is skipped.
    public DateTime? EventDateUtc { get; init; }

    // Inventory: capacity and remaining seats (if unavailable, fullness rule is skipped)
    public int? Capacity { get; init; }
    public int? RemainingSeats { get; init; }
}
