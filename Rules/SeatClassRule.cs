using TicketPriceEngine.Models;

namespace TicketPriceEngine.Rules;

public class SeatClassRule : IPriceRule
{
    private readonly Dictionary<string, decimal> _mults = new(StringComparer.OrdinalIgnoreCase)
    {
        ["standard"] = 1.0m,
        ["premium"] = 1.5m,
        ["vip"] = 2.5m
    };

    public void Apply(PricingContext ctx)
    {
        var mult = _mults.TryGetValue(ctx.SeatClass ?? "standard", out var m) ? m : 1.0m;
        var old = ctx.RunningPrice;
        var newPrice = ctx.BasePrice * mult * ctx.Quantity;
        ctx.SeatAdjustment = newPrice - (ctx.BasePrice * ctx.Quantity);
        ctx.RunningPrice = newPrice;
    }
}
