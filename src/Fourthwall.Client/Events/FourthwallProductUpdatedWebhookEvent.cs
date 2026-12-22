using Fourthwall.Client.Generated.Models.Openapi.Model;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a product was updated.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallProductUpdatedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    OfferUpdatedV1 Data
) : FourthwallWebhookEvent(Envelope);
