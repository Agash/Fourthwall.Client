using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>
/// An event whose type this client does not know. <see cref="FourthwallWebhookEvent.RawData"/> holds its payload.
/// </summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
public sealed record FourthwallUnknownWebhookEvent(FourthwallWebhookEnvelope Envelope)
    : FourthwallWebhookEvent(Envelope);
