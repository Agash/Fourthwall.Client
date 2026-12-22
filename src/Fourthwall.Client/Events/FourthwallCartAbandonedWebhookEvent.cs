using Fourthwall.Client.Generated.Models.Openapi.Model.CartAbandonedV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a cart was left for 1, 24 or 72 hours; <see cref="FourthwallWebhookEvent.Type"/> tells which.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallCartAbandonedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    CartAbandonedV1 Data
) : FourthwallWebhookEvent(Envelope);
