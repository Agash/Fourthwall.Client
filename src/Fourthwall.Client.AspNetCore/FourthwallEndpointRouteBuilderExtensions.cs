using Agash.Webhook.AspNetCore;
using Fourthwall.Client.Events;
using Fourthwall.Client.Options;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Fourthwall.Client.AspNetCore;

/// <summary>Receives Fourthwall webhooks in ASP.NET Core.</summary>
public static class FourthwallEndpointRouteBuilderExtensions
{
    /// <summary>Maps a POST endpoint that verifies every delivery with the same options.</summary>
    /// <param name="endpoints">The route builder.</param>
    /// <param name="pattern">The route pattern.</param>
    /// <param name="options">What the deliveries are verified with.</param>
    /// <param name="onEventAsync">Receives each verified event.</param>
    /// <returns>The endpoint, to add conventions to.</returns>
    public static IEndpointConventionBuilder MapFourthwallWebhook(
        this IEndpointRouteBuilder endpoints,
        string pattern,
        FourthwallWebhookOptions options,
        Func<FourthwallWebhookEvent, HttpContext, CancellationToken, Task> onEventAsync
    ) => endpoints.MapWebhook(pattern, options, onEventAsync);

    /// <summary>
    /// Maps a POST endpoint that resolves the options for each request, for example by a route value when one
    /// application serves several accounts.
    /// </summary>
    /// <param name="endpoints">The route builder.</param>
    /// <param name="pattern">The route pattern.</param>
    /// <param name="options">How requests are verified and what receives their events and results.</param>
    /// <returns>The endpoint, to add conventions to.</returns>
    public static IEndpointConventionBuilder MapFourthwallWebhook(
        this IEndpointRouteBuilder endpoints,
        string pattern,
        WebhookEndpointOptions<FourthwallWebhookEvent, FourthwallWebhookOptions> options
    ) => endpoints.MapWebhook(pattern, options);
}
