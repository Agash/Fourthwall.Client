using Fourthwall.Client.Abstractions;
using Fourthwall.Client.Authentication;
using Fourthwall.Client.Generated;
using Fourthwall.Client.Generated.Membership;
using Fourthwall.Client.Generated.Storefront;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Fourthwall.Client;

/// <summary>
/// Creates the API clients. Their requests go through the <see cref="HttpClientName"/> client of
/// <see cref="IHttpClientFactory"/>, which <c>AddFourthwallClient</c> configures with Kiota's middleware.
/// </summary>
/// <param name="httpClients">Creates the <see cref="HttpClientName"/> clients.</param>
public sealed class FourthwallClientFactory(IHttpClientFactory httpClients)
    : IFourthwallClientFactory
{
    /// <summary>The name of the <see cref="HttpClient"/> every request goes through.</summary>
    public const string HttpClientName = "Fourthwall";

    private const string ApiAddress = "https://api.fourthwall.com";
    private const string StorefrontHost = "storefront-api.fourthwall.com";

    private readonly IHttpClientFactory _httpClients = httpClients
        ?? throw new ArgumentNullException(nameof(httpClients));

    /// <inheritdoc/>
    public FourthwallApiClient CreatePlatformClient(FourthwallCredentials credentials) =>
        new(Adapter(SignedInWith(credentials), ApiAddress));

    /// <inheritdoc/>
    public FourthwallMembershipClient CreateMembershipClient(FourthwallCredentials credentials) =>
        new(Adapter(SignedInWith(credentials), ApiAddress));

    /// <inheritdoc/>
    public FourthwallStorefrontClient CreateStorefrontClient(string storefrontToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storefrontToken);
        return new FourthwallStorefrontClient(
            Adapter(
                new ApiKeyAuthenticationProvider(
                    storefrontToken,
                    "storefront_token",
                    ApiKeyAuthenticationProvider.KeyLocation.QueryParameter,
                    StorefrontHost
                ),
                $"https://{StorefrontHost}"
            )
        );
    }

    private static FourthwallAuthenticationProvider SignedInWith(FourthwallCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return new FourthwallAuthenticationProvider(credentials);
    }

    private HttpClientRequestAdapter Adapter(
        IAuthenticationProvider authentication,
        string address
    ) =>
        new(authentication, httpClient: _httpClients.CreateClient(HttpClientName))
        {
            BaseUrl = address,
        };
}
