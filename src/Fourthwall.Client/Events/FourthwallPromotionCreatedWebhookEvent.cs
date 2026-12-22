using Fourthwall.Client.Generated.Models.Openapi.Model.Promotions;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a promotion was created.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallPromotionCreatedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    PromotionV1 Data
) : FourthwallWebhookEvent(Envelope);
