using System.Text.Json;
using Agash.Webhook.Abstractions;
using Fourthwall.Client.Abstractions;
using Fourthwall.Client.Events;
using Fourthwall.Client.Json;
using Fourthwall.Client.Models;
using Fourthwall.Client.Options;

namespace Fourthwall.Client.Webhooks;

/// <summary>
/// Provides the default transport-neutral implementation for processing Fourthwall webhook requests.
/// </summary>
public sealed class FourthwallWebhookHandler : IFourthwallWebhookHandler
{
    private readonly FourthwallWebhookSignatureVerifier _signatureVerifier;

    /// <summary>
    /// Initializes a new instance of the <see cref="FourthwallWebhookHandler"/> class.
    /// </summary>
    /// <param name="signatureVerifier">The signature verifier used to validate webhook deliveries.</param>
    public FourthwallWebhookHandler(FourthwallWebhookSignatureVerifier signatureVerifier)
    {
        _signatureVerifier = signatureVerifier
            ?? throw new ArgumentNullException(nameof(signatureVerifier));
    }

    /// <inheritdoc />
    public Task<WebhookHandleResult<FourthwallWebhookEvent>> HandleAsync(
        WebhookRequest request,
        FourthwallWebhookOptions options,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);

        cancellationToken.ThrowIfCancellationRequested();

        if (!string.Equals(request.Method, "POST", StringComparison.OrdinalIgnoreCase))
        {
            return Failure(
                405,
                false,
                false,
                "Unsupported HTTP method. Fourthwall webhooks must use POST."
            );
        }

        if (!request.HasContentType("application/json"))
        {
            return Failure(
                400,
                false,
                false,
                "Unsupported content type. Expected application/json."
            );
        }

        if (!string.IsNullOrEmpty(options.SigningSecret))
        {
            string signatureHeaderName = FourthwallWebhookSignatureVerifier.GetHeaderName(
                options.SignatureMode
            );
            string? providedSignature = request.GetFirstHeaderValue(signatureHeaderName);

            if (!_signatureVerifier.Verify(request.Body, providedSignature, options.SigningSecret))
            {
                return Failure(
                    401,
                    false,
                    false,
                    $"The Fourthwall webhook signature in header '{signatureHeaderName}' was missing or invalid."
                );
            }
        }

        FourthwallWebhookEnvelope? envelope;
        try
        {
            envelope = JsonSerializer.Deserialize(
                request.Body,
                FourthwallJsonSerializerContext.Default.FourthwallWebhookEnvelope
            );
        }
        catch (JsonException ex)
        {
            return Failure(
                400,
                true,
                false,
                $"The request body did not contain valid Fourthwall JSON: {ex.Message}"
            );
        }

        if (envelope is null)
        {
            return Failure(
                400,
                true,
                false,
                "The Fourthwall webhook payload could not be deserialized."
            );
        }

        FourthwallWebhookEvent? evt;
        try
        {
            evt = FourthwallWebhookEventReader.Read(envelope);
        }
        catch (Exception ex)
            when (ex is JsonException or InvalidOperationException or FormatException)
        {
            return Failure(
                400,
                true,
                false,
                $"The payload of the Fourthwall event '{envelope.Type}' could not be read: {ex.Message}"
            );
        }

        if (evt is null)
        {
            return Failure(
                400,
                true,
                false,
                $"The Fourthwall event '{envelope.Type}' has no payload."
            );
        }

        bool isKnownEvent = evt is not FourthwallUnknownWebhookEvent;

        return Task.FromResult(
            new WebhookHandleResult<FourthwallWebhookEvent>
            {
                Response = WebhookResponse.Empty(200),
                IsAuthenticated = true,
                IsKnownEvent = isKnownEvent,
                Event = evt,
                FailureReason = null,
            }
        );
    }

    private static Task<WebhookHandleResult<FourthwallWebhookEvent>> Failure(
        int statusCode,
        bool isAuthenticated,
        bool isKnownEvent,
        string failureReason
    )
    {
        return Task.FromResult(
            new WebhookHandleResult<FourthwallWebhookEvent>
            {
                Response = WebhookResponse.Empty(statusCode),
                IsAuthenticated = isAuthenticated,
                IsKnownEvent = isKnownEvent,
                Event = null,
                FailureReason = failureReason,
            }
        );
    }
}
