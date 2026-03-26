namespace WebGourmet.Infrastructure.Configuration;

public sealed class PaymentOptions
{
    public const string SectionName = "Payments";

    public string DefaultProvider { get; set; } = "Mock";
    public StripeOptions Stripe { get; set; } = new();
}

public sealed class StripeOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
    public bool UseSandbox { get; set; } = true;
}
