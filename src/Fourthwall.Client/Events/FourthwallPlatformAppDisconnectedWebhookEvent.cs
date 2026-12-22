using Fourthwall.Client.Generated.Models.Openapi.Model;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>Sent when the shop disconnected the platform app.</summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
/// <param name="Data">The event's payload.</param>
public sealed record FourthwallPlatformAppDisconnectedWebhookEvent(
    FourthwallWebhookEnvelope Envelope,
    PlatformAppDisconnectedV1 Data
) : FourthwallWebhookEvent(Envelope);
