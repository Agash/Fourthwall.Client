using Fourthwall.Client.Generated.Models.Openapi.Model.OfferAbstractV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a product was created.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallProductCreatedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    OfferFullV1 Data
) : FourthwallWebhookEvent(Envelope);
