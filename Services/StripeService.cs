using Stripe;
using Stripe.Checkout;

namespace FitnessHub.Services;

/// <summary>
/// Wraps Stripe Checkout Session creation and retrieval.
/// Uses test/sandbox API keys — no real money moves.
/// </summary>
public class StripeService
{
    private readonly string _secretKey;
    public string PublishableKey { get; }

    public StripeService(IConfiguration config)
    {
        _secretKey     = config["Stripe:SecretKey"]!;
        PublishableKey = config["Stripe:PublishableKey"]!;
    }

    /// <summary>Creates a hosted Stripe Checkout session and returns the redirect URL.</summary>
    public Session CreateCheckoutSession(
        decimal amount, string planTitle, int registrationId,
        string successUrl, string cancelUrl)
    {
        StripeConfiguration.ApiKey = _secretKey;

        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency    = "myr",
                        UnitAmount  = (long)(amount * 100), // cents/sen
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name        = $"FitnessHub — {planTitle}",
                            Description = "Gym membership activation"
                        }
                    },
                    Quantity = 1
                }
            },
            Mode       = "payment",
            SuccessUrl = successUrl,
            CancelUrl  = cancelUrl,
            Metadata   = new Dictionary<string, string>
            {
                { "registrationId", registrationId.ToString() }
            }
        };

        var service = new SessionService();
        return service.Create(options);
    }

    /// <summary>Retrieves a Checkout session to verify payment_status after redirect.</summary>
    public Session GetSession(string sessionId)
    {
        StripeConfiguration.ApiKey = _secretKey;
        var service = new SessionService();
        return service.Get(sessionId);
    }
}
