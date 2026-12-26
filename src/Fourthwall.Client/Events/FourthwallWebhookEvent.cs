using System.Text.Json;
using Fourthwall.Client.Models;

namespace Fourthwall.Client.Events;

/// <summary>
/// The base of all Fourthwall webhook events. Each event kind is a record that adds its typed <c>Data</c>.
/// </summary>
/// <param name="Envelope">The delivery the event arrived in.</param>
public closed record FourthwallWebhookEvent(FourthwallWebhookEnvelope Envelope)
{
    /// <summary>Gets the unique event identifier.</summary>
    public string Id => Envelope.Id;

    /// <summary>Gets the originating webhook configuration identifier.</summary>
    public string WebhookId => Envelope.WebhookId;

    /// <summary>Gets the originating shop identifier.</summary>
    public string ShopId => Envelope.ShopId;

    /// <summary>Gets the event type, one of <see cref="FourthwallWebhookEventType"/> for a known event.</summary>
    public string Type => Envelope.Type;

    /// <summary>Gets the API version of the payload.</summary>
    public string ApiVersion => Envelope.ApiVersion;

    /// <summary>Gets the time the event was created.</summary>
    public DateTimeOffset CreatedAt => Envelope.CreatedAt;

    /// <summary>Gets a value indicating whether the event contains test data.</summary>
    public bool TestMode => Envelope.TestMode;

    /// <summary>
    /// Gets the event's <c>data</c> object exactly as Fourthwall sent it. Unlike the typed model it serializes with
    /// System.Text.Json without reflection, so it is what to store or forward when the event has to outlive the
    /// request (a journal, a queue).
    /// </summary>
    public JsonElement RawData => Envelope.Data;
}
