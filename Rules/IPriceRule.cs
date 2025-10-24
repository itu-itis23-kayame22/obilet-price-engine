using TicketPriceEngine.Models;

namespace TicketPriceEngine.Rules;

public interface IPriceRule
{
    // Simple synchronous API for demo. In real systems make this async.
    void Apply(PricingContext ctx);
}
