// In TicketPriceEngine/Models/PriceBreakdown.cs
namespace TicketPriceEngine.Models;

public class PriceBreakdown
{
    public decimal BasePrice { get; set; }
    public decimal SeatAdjustment { get; set; }
    public decimal DemandAdjustment { get; set; }
    public decimal PromoAdjustment { get; set; }
    public decimal Tax { get; set; }
    public decimal Fees { get; set; }
    public decimal FinalPrice { get; set; }
}