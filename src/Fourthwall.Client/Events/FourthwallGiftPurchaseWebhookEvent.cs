using Fourthwall.Client.Generated.Models.Openapi.Model.GiftPurchaseV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>
/// Sent when a supporter bought gifts, or when a draw starts for a giveaway that the creator pays for.
/// </summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallGiftPurchaseWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    GiftPurchaseV1 Data
) : FourthwallWebhookEvent(Envelope);
