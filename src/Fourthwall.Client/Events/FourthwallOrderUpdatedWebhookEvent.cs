using Fourthwall.Client.Generated.Models.Openapi.Model.OrderUpdatedV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when an order's status, shipping address or email changed.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallOrderUpdatedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    OrderUpdatedV1 Data
) : FourthwallWebhookEvent(Envelope);
