using Agash.Webhook.Abstractions;
using Fourthwall.Client.Abstractions;
using Fourthwall.Client.Events;
using Fourthwall.Client.Options;
using Fourthwall.Client.Webhooks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Fourthwall.Client.DependencyInjection;

/// <summary>Dependency injection registration for Fourthwall.Client.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds <see cref="IFourthwallClientFactory"/>, the webhook handler, and the
    /// <see cref="FourthwallClientFactory.HttpClientName"/> HTTP client with Kiota's middleware. Configure that client
    /// further (proxy, primary handler) with <c>AddHttpClient(FourthwallClientFactory.HttpClientName)</c>.
    /// </summary>
    /// <param name="services">The service collection to modify.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddFourthwallClient(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _ = services
            .AddHttpClient(FourthwallClientFactory.HttpClientName)
            .ConfigureAdditionalHttpMessageHandlers(
                static (handlers, _) =>
                {
                    foreach (
                        DelegatingHandler handler in KiotaClientFactory.CreateDefaultHandlers()
                    )
                    {
                        handlers.Add(handler);
                    }
                }
            );

        services.TryAddSingleton<IFourthwallClientFactory, FourthwallClientFactory>();
        services.TryAddSingleton<
            IWebhookHandler<FourthwallWebhookEvent, FourthwallWebhookOptions>,
            FourthwallWebhookHandler
        >();
        return services;
    }
}
