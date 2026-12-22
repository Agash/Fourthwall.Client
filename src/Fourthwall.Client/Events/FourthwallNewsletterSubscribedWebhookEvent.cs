using Fourthwall.Client.Generated.Models.Openapi.Model;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when somebody subscribed to the newsletter.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallNewsletterSubscribedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    NewsletterSubscribedV1 Data
) : FourthwallWebhookEvent(Envelope);
