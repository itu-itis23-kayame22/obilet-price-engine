// In TicketPriceEngine/Models/PriceResponse.cs
namespace TicketPriceEngine.Models;

public class PriceResponse
{
    public decimal FinalPrice { get; set; }
    public PriceBreakdown Breakdown { get; set; } = new();
}