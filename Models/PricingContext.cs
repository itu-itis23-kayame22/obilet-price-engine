// Put this in TicketPriceEngine/Models/PricingContext.cs
namespace TicketPriceEngine.Models;

public class PricingContext
{
    // Request properties
    public Guid EventId { get; set; }
    public string SeatClass { get; set; } = "standard";
    public int Quantity { get; set; } = 1;
    public string? PromoCode { get; set; }
    public DateTime RequestTimeUtc { get; set; }
    public string Currency { get; set; } = "USD";
    
    // Event properties
    public DateTime? EventDateUtc { get; set; }
    public int? Capacity { get; set; }
    public int? RemainingSeats { get; set; }

    // Running calculations
    public decimal BasePrice { get; set; } // Base price per ticket
    public decimal RunningPrice { get; set; } // The total price as it's being calculated

    // Adjustments (for the breakdown)
    public decimal SeatAdjustment { get; set; }
    public decimal DemandAdjustment { get; set; }
    public decimal PromoAdjustment { get; set; }
    public decimal Tax { get; set; }
    public decimal Fees { get; set; }
}