using TicketPriceEngine.Models;

namespace TicketPriceEngine.Rules;

public class FullnessRule : IPriceRule
{
    // If occupancy >= 80% then increase price by 20%
    private readonly decimal _occupancyUpperThreshold = 0.80m;
    private readonly decimal _priceIncreaseMarkup = 0.20m;

    // If occupancy < 20% then decrease price by 10%
    private readonly decimal _occupancyLowerThreshold = 0.20m;
    private readonly decimal _priceDecreaseMarkdown = 0.10m;

    public void Apply(PricingContext ctx)
    {
        if (!ctx.Capacity.HasValue || !ctx.RemainingSeats.HasValue || ctx.Capacity.Value <= 0)
            return; // insufficient data — skip

        var capacity = ctx.Capacity.Value;
        var remaining = ctx.RemainingSeats.Value;
        
        // clamp remaining
        if (remaining < 0) remaining = 0;
        if (remaining > capacity) remaining = capacity;

        var occupancy = 1m - ((decimal)remaining / (decimal)capacity); // fraction occupied

        if (occupancy >= _occupancyUpperThreshold)
        {
            // High occupancy: Increase price
            var increase = Math.Round(ctx.RunningPrice * _priceIncreaseMarkup, 2);
            ctx.DemandAdjustment += increase;
            ctx.RunningPrice += increase;
        }
        else if (occupancy < _occupancyLowerThreshold)
        {
            // Low occupancy: Decrease price
            var decrease = Math.Round(ctx.RunningPrice * _priceDecreaseMarkdown, 2);
            ctx.DemandAdjustment -= decrease; // Note the subtraction
            ctx.RunningPrice -= decrease;     // Note the subtraction
        }
        // If occupancy is between 20% (inclusive) and 80% (exclusive), no change is applied.
    }
}