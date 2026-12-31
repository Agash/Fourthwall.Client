using Fourthwall.Client.Generated.Models.Openapi.Model;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a collection was created or updated.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallCollectionUpdatedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    CollectionV1 Data
) : FourthwallWebhookEvent(Envelope);
