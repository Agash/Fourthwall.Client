namespace Fourthwall.Client.Options;

/// <summary>Which kind of webhook signs the deliveries. Each kind has its own key and header.</summary>
public enum FourthwallWebhookSignatureMode
{
    /// <summary>A webhook of one shop, signed with the shop's signing secret.</summary>
    ShopWebhook = 0,

    /// <summary>A webhook of a platform app, signed with the app's HMAC key.</summary>
    PlatformAppWebhook = 1,
}
