using System.Security.Cryptography;
using System.Text;
using Agash.Webhook.Abstractions;
using Fourthwall.Client.Events;
using Fourthwall.Client.Options;
using Fourthwall.Client.Webhooks;

namespace Fourthwall.Client.Tests.Webhooks;

/// <summary>How Fourthwall's deliveries are verified.</summary>
[TestClass]
public sealed class FourthwallWebhookHandlerTests(TestContext testContext)
{
    private const string Secret = "test-signing-secret";

    private const string Delivery = """
        {
          "id": "evt-1",
          "webhookId": "wh-1",
          "shopId": "shop-1",
          "type": "UNKNOWN_EVENT_TYPE",
          "apiVersion": "2024-01-01",
          "createdAt": "2026-04-23T12:00:00Z",
          "testMode": false,
          "data": { "note": "kept" }
        }
        """;

    [TestMethod]
    [DataRow(FourthwallWebhookSignatureMode.ShopWebhook, FourthwallWebhookHeaders.ShopSignature)]
    [DataRow(
        FourthwallWebhookSignatureMode.PlatformAppWebhook,
        FourthwallWebhookHeaders.PlatformAppSignature
    )]
    public async Task HandleAsync_SignedForTheMode_IsAuthenticated(
        FourthwallWebhookSignatureMode mode,
        string header
    )
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            Delivery,
            header,
            Sign(Delivery, Secret),
            Secret,
            mode
        );

        Assert.AreEqual(200, result.Response.StatusCode);
        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsFalse(result.IsKnownEvent);
        Assert.IsNotNull(result.Event);
        Assert.AreEqual("kept", result.Event.RawData.GetProperty("note").GetString());
    }

    [TestMethod]
    [DataRow(FourthwallWebhookHeaders.ShopSignature, "aW52YWxpZA==")]
    [DataRow(FourthwallWebhookHeaders.ShopSignature, "not base64")]
    [DataRow("X-Other", "aW52YWxpZA==")]
    public async Task HandleAsync_WrongSignature_Returns401(string header, string signature)
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            Delivery,
            header,
            signature,
            Secret
        );

        Assert.AreEqual(401, result.Response.StatusCode);
        Assert.IsFalse(result.IsAuthenticated);
        Assert.IsNull(result.Event);
    }

    [TestMethod]
    public async Task HandleAsync_SignedForTheOtherMode_Returns401()
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            Delivery,
            FourthwallWebhookHeaders.PlatformAppSignature,
            Sign(Delivery, Secret),
            Secret
        );

        Assert.AreEqual(401, result.Response.StatusCode);
    }

    [TestMethod]
    [DataRow(Secret, true)]
    [DataRow("another secret", false)]
    [DataRow(null, false)]
    public async Task HandleAsync_SignatureNotRequired_SaysWhetherItMatched(
        string? secret,
        bool isAuthenticated
    )
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            Delivery,
            FourthwallWebhookHeaders.ShopSignature,
            Sign(Delivery, Secret),
            secret,
            requireValidSignature: false
        );

        Assert.AreEqual(200, result.Response.StatusCode);
        Assert.AreEqual(isAuthenticated, result.IsAuthenticated);
        Assert.IsNotNull(result.Event);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public async Task HandleAsync_NoSecret_Throws(string? secret) =>
        await Assert.ThrowsAsync<ArgumentException>(() =>
            HandleAsync(
                Delivery,
                FourthwallWebhookHeaders.ShopSignature,
                Sign(Delivery, Secret),
                secret
            )
        );

    [TestMethod]
    [DataRow("{ not valid json }")]
    [DataRow("null")]
    public async Task HandleAsync_UnreadableDelivery_Returns400(string body)
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            body,
            FourthwallWebhookHeaders.ShopSignature,
            Sign(body, Secret),
            Secret
        );

        Assert.AreEqual(400, result.Response.StatusCode);
        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsNull(result.Event);
    }

    private static string Sign(string body, string secret) =>
        Convert.ToBase64String(
            HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(body))
        );

    private Task<WebhookHandleResult<FourthwallWebhookEvent>> HandleAsync(
        string body,
        string header,
        string signature,
        string? secret,
        FourthwallWebhookSignatureMode mode = FourthwallWebhookSignatureMode.ShopWebhook,
        bool requireValidSignature = true
    )
    {
        WebhookRequest request = new()
        {
            Method = "POST",
            Path = "/webhooks/fourthwall",
            ContentType = "application/json",
            Headers = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                [header] = [signature],
            },
            Body = Encoding.UTF8.GetBytes(body),
        };
        FourthwallWebhookOptions options = new()
        {
            SigningSecret = secret,
            SignatureMode = mode,
            RequireValidSignature = requireValidSignature,
        };
        return new FourthwallWebhookHandler().HandleAsync(
            request,
            options,
            testContext.CancellationToken
        );
    }
}
