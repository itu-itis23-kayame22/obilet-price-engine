using Microsoft.AspNetCore.Mvc;
using TicketPriceEngine.Models;
using TicketPriceEngine.Services;

namespace TicketPriceEngine.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricesController : ControllerBase
{
    private readonly PricingService _pricing;

    public PricesController(PricingService pricing)
    {
        _pricing = pricing;
    }

    // Example: GET /api/prices?eventId={guid}&seatClass=standard&quantity=2&promo=
    [HttpGet]
    public async Task<IActionResult> GetPrice(
        [FromQuery] Guid eventId,
        [FromQuery] string seatClass = "standard",
        [FromQuery] int quantity = 1,
        [FromQuery] string? promo = null,
        [FromQuery] DateTime? eventDateUtc = null,
        [FromQuery] int? capacity = null,
        [FromQuery] int? remainingSeats = null)
{
    var req = new PriceRequest
    {
        EventId = eventId == Guid.Empty ? Guid.NewGuid() : eventId,
        SeatClass = seatClass,
        Quantity = quantity,
        PromoCode = promo,
        RequestTimeUtc = DateTime.UtcNow,
        Currency = "USD",
        EventDateUtc = eventDateUtc,
        Capacity = capacity,
        RemainingSeats = remainingSeats
    };

    var resp = await _pricing.CalculatePriceAsync(req);
    return Ok(resp);
}

}
