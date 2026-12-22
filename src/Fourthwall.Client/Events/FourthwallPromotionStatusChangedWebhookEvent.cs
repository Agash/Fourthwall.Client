using Fourthwall.Client.Generated.Models.Openapi.Model.Promotions;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a promotion was started or ended.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallPromotionStatusChangedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    PromotionV1 Data
) : FourthwallWebhookEvent(Envelope);
