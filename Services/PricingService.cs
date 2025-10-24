using TicketPriceEngine.Models;
using TicketPriceEngine.Rules;

namespace TicketPriceEngine.Services;

public class PricingService
{
    private readonly IEnumerable<IPriceRule> _rules;

    public PricingService(IEnumerable<IPriceRule> rules)
    {
        _rules = rules;
    }

    // Very small, synchronous pipeline demonstrating the pattern
    public Task<PriceResponse> CalculatePriceAsync(PriceRequest req)
    {
        // In a real app, fetch base price from DB. Here we hardcode for demo.
        decimal basePricePerTicket = req.SeatClass?.ToLowerInvariant() switch
        {
            "vip" => 150m,
            "premium" => 75m,
            _ => 40m
        };

        var ctx = new PricingContext
        {
            EventId = req.EventId,
            SeatClass = req.SeatClass ?? "standard",
            Quantity = req.Quantity > 0 ? req.Quantity : 1,
            PromoCode = req.PromoCode,
            RequestTimeUtc = req.RequestTimeUtc,
            BasePrice = basePricePerTicket,
            RunningPrice = basePricePerTicket * (req.Quantity > 0 ? req.Quantity : 1),
            Currency = req.Currency ?? "USD",
            EventDateUtc = req.EventDateUtc,
            Capacity = req.Capacity,
            RemainingSeats = req.RemainingSeats
        };


        // Apply rules in registration order
        foreach (var r in _rules)
        {
            r.Apply(ctx);
        }

        // Example: service fee per ticket
        ctx.Fees = 2.50m * ctx.Quantity;
        ctx.RunningPrice += ctx.Fees;

        // Final rounding
        ctx.RunningPrice = Math.Round(ctx.RunningPrice, 2);

        var breakdown = new PriceBreakdown
        {
            BasePrice = ctx.BasePrice * ctx.Quantity,
            SeatAdjustment = ctx.SeatAdjustment,
            DemandAdjustment = ctx.DemandAdjustment,
            PromoAdjustment = ctx.PromoAdjustment,
            Tax = ctx.Tax,
            Fees = ctx.Fees,
            FinalPrice = ctx.RunningPrice
        };

        var resp = new PriceResponse
        {
            FinalPrice = ctx.RunningPrice,
            Breakdown = breakdown
        };

        return Task.FromResult(resp);
    }
}
