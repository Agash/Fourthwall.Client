namespace Fourthwall.Client.Options;

/// <summary>How the deliveries of one webhook are verified.</summary>
public sealed class FourthwallWebhookOptions
{
    /// <summary>
    /// Gets the secret the deliveries are signed with. Null accepts deliveries without checking a signature; their
    /// results then say that they are not authenticated.
    /// </summary>
    public required string? SigningSecret { get; init; }

    /// <summary>Gets which kind of webhook signs the deliveries, which decides the signature's header.</summary>
    public FourthwallWebhookSignatureMode SignatureMode { get; init; } =
        FourthwallWebhookSignatureMode.ShopWebhook;
}
