using TicketPriceEngine.Models;

namespace TicketPriceEngine.Rules;

public class TimeToEventRule : IPriceRule
{
    // If time to event < 24 hours then add 15%
    private readonly TimeSpan _lateThreshold = TimeSpan.FromHours(24);
    private readonly decimal _lateMarkup = 0.15m;

    // If time to event > 30 days then decrease 15%
    private readonly TimeSpan _earlyThreshold = TimeSpan.FromDays(30);
    private readonly decimal _earlyMarkdown = 0.15m;

    public void Apply(PricingContext ctx)
    {
        if (!ctx.EventDateUtc.HasValue)
            return; // no event date supplied

        var eventDate = ctx.EventDateUtc.Value;
        var now = ctx.RequestTimeUtc == default ? DateTime.UtcNow : ctx.RequestTimeUtc;
        var timeLeft = eventDate - now;

        if (timeLeft <= _lateThreshold && timeLeft > TimeSpan.Zero)
        {
            // Late pricing: Increase price
            var increase = Math.Round(ctx.RunningPrice * _lateMarkup, 2);
            ctx.DemandAdjustment += increase;
            ctx.RunningPrice += increase;
        }
        else if (timeLeft > _earlyThreshold)
        {
            // Early bird: Decrease price
            var decrease = Math.Round(ctx.RunningPrice * _earlyMarkdown, 2);
            ctx.DemandAdjustment -= decrease; // Note the subtraction
            ctx.RunningPrice -= decrease;     // Note the subtraction
        }
        // If timeLeft is between 24 hours (exclusive) and 30 days (inclusive),
        // or if the event is already over (timeLeft <= 0), no change is applied.
    }
}