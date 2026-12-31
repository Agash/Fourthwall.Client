using System.Text;
using System.Text.Json;
using Agash.Webhook.Abstractions;
using Fourthwall.Client.Events;
using Fourthwall.Client.Generated.Models.Openapi.Model.Promotions;
using Fourthwall.Client.Options;
using Fourthwall.Client.Webhooks;

namespace Fourthwall.Client.Tests.Webhooks;

/// <summary>Every event of Fourthwall's published contract arrives as its typed event.</summary>
[TestClass]
public sealed class FourthwallWebhookContractTests(TestContext testContext)
{
    private readonly FourthwallWebhookHandler _handler = new();

    public static IEnumerable<string> ContractEventTypes
    {
        get
        {
            using var contract = JsonDocument.Parse(
                File.ReadAllBytes(Path.Join(AppContext.BaseDirectory, "fourthwall-platform.json"))
            );
            return
            [
                .. contract
                    .RootElement.GetProperty("webhooks")
                    .EnumerateObject()
                    .Select(static webhook => webhook.Name),
            ];
        }
    }

    [TestMethod]
    [DynamicData(nameof(ContractEventTypes))]
    public async Task HandleAsync_EventOfTheContract_IsKnown(string type)
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(type, "{}");

        Assert.AreEqual(200, result.Response.StatusCode, result.FailureReason);
        Assert.IsTrue(result.IsKnownEvent);
        Assert.IsNotNull(result.Event);
        Assert.AreEqual(type, result.Event.Type);
    }

    [TestMethod]
    public async Task HandleAsync_Donation_ReadsThePayload()
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            FourthwallWebhookEventType.Donation,
            """{"id":"don-1","username":"Sam","message":"hi","amounts":{"total":{"value":10.5,"currency":"USD"}}}"""
        );

        FourthwallDonationWebhookEvent donation =
            Assert.IsInstanceOfType<FourthwallDonationWebhookEvent>(result.Event);
        Assert.AreEqual("Sam", donation.Data.Username);
        Assert.IsNotNull(donation.Data.Amounts);
        Assert.IsNotNull(donation.Data.Amounts.Total);
        Assert.AreEqual(10.5, donation.Data.Amounts.Total.Value);
        Assert.AreEqual("don-1", donation.RawData.GetProperty("id").GetString());
    }

    [TestMethod]
    public async Task HandleAsync_Promotion_ReadsTheConcreteKind()
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            FourthwallWebhookEventType.PromotionCreated,
            """{"type":"SHOP_SINGLE","code":"SAVE10"}"""
        );

        FourthwallPromotionCreatedWebhookEvent promotion =
            Assert.IsInstanceOfType<FourthwallPromotionCreatedWebhookEvent>(result.Event);
        SingleShopPromotionV1 single = Assert.IsInstanceOfType<SingleShopPromotionV1>(
            promotion.Data
        );
        Assert.AreEqual("SAVE10", single.Code);
    }

    [TestMethod]
    [DataRow("""{"id":"a","id":"b"}""", DisplayName = "Repeated key in the payload")]
    [DataRow("null", DisplayName = "No payload")]
    public async Task HandleAsync_UnreadablePayload_Returns400WithTheReason(string data)
    {
        WebhookHandleResult<FourthwallWebhookEvent> result = await HandleAsync(
            FourthwallWebhookEventType.Donation,
            data
        );

        Assert.AreEqual(400, result.Response.StatusCode);
        Assert.IsNull(result.Event);
        Assert.IsFalse(string.IsNullOrEmpty(result.FailureReason));
    }

    private Task<WebhookHandleResult<FourthwallWebhookEvent>> HandleAsync(
        string type,
        string data
    ) =>
        _handler.HandleAsync(
            new WebhookRequest
            {
                Method = "POST",
                Path = "/webhooks/fourthwall",
                ContentType = "application/json",
                Headers = new Dictionary<string, string[]>(),
                Body = Encoding.UTF8.GetBytes(
                    $$"""
                    {"id":"evt-1","webhookId":"wh-1","shopId":"shop-1","type":"{{type}}","apiVersion":"V1","createdAt":"2026-04-23T12:00:00Z","testMode":false,"data":{{data}}}
                    """
                ),
            },
            new FourthwallWebhookOptions { RequireValidSignature = false },
            testContext.CancellationToken
        );
}
