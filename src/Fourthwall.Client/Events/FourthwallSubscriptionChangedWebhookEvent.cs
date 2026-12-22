using Fourthwall.Client.Generated.Models.Openapi.Model.MembershipSupporterV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a supporter's membership changed tier or billing interval.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallSubscriptionChangedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    MembershipSupporterV1 Data
) : FourthwallWebhookEvent(Envelope);
