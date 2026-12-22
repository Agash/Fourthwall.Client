using Fourthwall.Client.Generated.Models.Openapi.Model.DonationV1;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when a donation was received.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallDonationWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    DonationV1 Data
) : FourthwallWebhookEvent(Envelope);
