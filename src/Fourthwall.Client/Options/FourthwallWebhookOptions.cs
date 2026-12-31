namespace Fourthwall.Client.Options;

/// <summary>How the deliveries of one webhook are verified.</summary>
public sealed class FourthwallWebhookOptions
{
    /// <summary>
    /// Gets the key the deliveries are signed with: a shop's signing secret for
    /// <see cref="FourthwallWebhookSignatureMode.ShopWebhook"/>, the app's HMAC key for
    /// <see cref="FourthwallWebhookSignatureMode.PlatformAppWebhook"/>. A delivery cannot be handled without it
    /// unless <see cref="RequireValidSignature"/> is <see langword="false"/>.
    /// </summary>
    public string? SigningSecret { get; init; }

    /// <summary>Gets which kind of webhook signs the deliveries, which decides the signature's header.</summary>
    public FourthwallWebhookSignatureMode SignatureMode { get; init; } =
        FourthwallWebhookSignatureMode.ShopWebhook;

    /// <summary>
    /// Gets a value indicating whether only signed deliveries are accepted. When it is <see langword="false"/>,
    /// anyone who knows the address can send events; <c>IsAuthenticated</c> says of each whether its signature
    /// matched <see cref="SigningSecret"/>.
    /// </summary>
    public bool RequireValidSignature { get; init; } = true;
}
