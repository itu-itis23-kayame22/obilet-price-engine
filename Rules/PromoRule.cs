using TicketPriceEngine.Models;
using System.Globalization;

namespace TicketPriceEngine.Rules;

public class PromoRule : IPriceRule
{
    public void Apply(PricingContext ctx)
    {
        if (string.IsNullOrWhiteSpace(ctx.PromoCode))
            return;

        var code = ctx.PromoCode.Trim().ToUpperInvariant();

        if (code == "HALF")
        {
            var discount = Math.Round(ctx.RunningPrice * 0.5m, 2);
            ctx.PromoAdjustment -= discount;
            ctx.RunningPrice -= discount;
        }
        else if (code == "10OFF")
        {
            // $10 off per ticket
            var discount = 10m * ctx.Quantity;
            ctx.PromoAdjustment -= discount;
            ctx.RunningPrice -= discount;
        }
        // Add more coupon logic here (percentage, fixed, min qty, expiration) — ideally validate against DB
    }
}
