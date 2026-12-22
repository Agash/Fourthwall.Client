using Fourthwall.Client.Generated.Models.Openapi.Model;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a thank-you was sent to a supporter.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallThankYouSentWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    ThankYouV1 Data
) : FourthwallWebhookEvent(Envelope);
