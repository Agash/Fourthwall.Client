using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using Agash.Webhook.Abstractions;
using Fourthwall.Client.Events;
using Fourthwall.Client.Json;
using Fourthwall.Client.Models;
using Fourthwall.Client.Options;

namespace Fourthwall.Client.Webhooks;

/// <summary>
/// Reads Fourthwall's webhook deliveries: checks the signature of the body and turns the payload into a typed event.
/// The handler keeps no state, so one instance serves every shop.
/// </summary>
public sealed class FourthwallWebhookHandler
    : WebhookHandler<FourthwallWebhookEvent, FourthwallWebhookOptions>
{
    /// <inheritdoc/>
    protected override Task<WebhookHandleResult<FourthwallWebhookEvent>> HandleDeliveryAsync(
        WebhookRequest request,
        FourthwallWebhookOptions options,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);

        if (options.SigningSecret is not { } secret)
        {
            return Task.FromResult(Read(request.Body) with { IsAuthenticated = false });
        }

        string header =
            options.SignatureMode == FourthwallWebhookSignatureMode.PlatformAppWebhook
                ? FourthwallWebhookHeaders.PlatformAppSignature
                : FourthwallWebhookHeaders.ShopSignature;
        return Task.FromResult(
            WebhookSignature.IsBase64Hmac(
                HashAlgorithmName.SHA256,
                secret,
                request.GetFirstHeaderValue(header),
                request.Body
            )
                ? Read(request.Body)
                : WebhookHandleResult.Rejected<FourthwallWebhookEvent>(
                    (int)HttpStatusCode.Unauthorized,
                    $"The signature in '{header}' is missing or does not match."
                )
        );
    }

    private static WebhookHandleResult<FourthwallWebhookEvent> Read(ReadOnlyMemory<byte> body)
    {
        string payload = "delivery";
        try
        {
            FourthwallWebhookEnvelope? envelope = JsonSerializer.Deserialize(
                body.Span,
                FourthwallJsonSerializerContext.Default.FourthwallWebhookEnvelope
            );
            payload = envelope?.Type ?? payload;
            return
                envelope is not null
                && FourthwallWebhookEventReader.Read(envelope) is { } webhookEvent
                ? WebhookHandleResult.Accepted(
                    webhookEvent,
                    isKnownEvent: webhookEvent is not FourthwallUnknownWebhookEvent
                )
                : Unread($"The {payload} has no payload.");
        }
        catch (Exception ex)
            when (ex is JsonException or InvalidOperationException or FormatException)
        {
            return Unread($"The {payload} could not be read: {ex.Message}");
        }
    }

    private static WebhookHandleResult<FourthwallWebhookEvent> Unread(string reason) =>
        WebhookHandleResult.Unread<FourthwallWebhookEvent>(reason);
}
