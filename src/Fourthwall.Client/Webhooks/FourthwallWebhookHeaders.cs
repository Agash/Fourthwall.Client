namespace Fourthwall.Client.Webhooks;

/// <summary>The headers Fourthwall signs its deliveries with.</summary>
public static class FourthwallWebhookHeaders
{
    /// <summary>The signature of a shop's webhooks.</summary>
    public const string ShopSignature = "X-Fourthwall-Hmac-SHA256";

    /// <summary>The signature of a platform app's webhooks.</summary>
    public const string PlatformAppSignature = "X-Fourthwall-Hmac-Apps-SHA256";
}
