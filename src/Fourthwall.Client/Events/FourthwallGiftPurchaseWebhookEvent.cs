using Fourthwall.Client.Generated.Models.Openapi.Model.GiftPurchaseV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a supporter bought gifts.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallGiftPurchaseWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    GiftPurchaseV1 Data
) : FourthwallWebhookEvent(Envelope);
