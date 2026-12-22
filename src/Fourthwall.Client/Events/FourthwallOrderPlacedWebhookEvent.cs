using Fourthwall.Client.Generated.Models.Openapi.Model.OrderV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when an order was placed and paid.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallOrderPlacedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    OrderV1 Data
) : FourthwallWebhookEvent(Envelope);
