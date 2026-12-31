using System.Text.Json;
using Fourthwall.Client.Json;

namespace Fourthwall.Client.Authentication;

/// <summary>Connects shops to a platform app and refreshes their tokens.</summary>
/// <param name="httpClient">Sends the requests. The caller owns it.</param>
/// <param name="options">The app.</param>
/// <param name="timeProvider">The clock token lifetimes are measured with; null is the system's.</param>
public sealed class FourthwallOAuthClient(
    HttpClient httpClient,
    FourthwallOAuthOptions options,
    TimeProvider? timeProvider = null
)
{
    private static readonly Uri _tokenEndpoint = new(
        "https://api.fourthwall.com/open-api/v1.0/platform/token"
    );

    private readonly HttpClient _httpClient = httpClient
        ?? throw new ArgumentNullException(nameof(httpClient));

    private readonly FourthwallOAuthOptions _options = options
        ?? throw new ArgumentNullException(nameof(options));

    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;

    /// <summary>The address that asks a shop's owner to connect the app to the shop they are signed in to.</summary>
    /// <param name="state">Comes back with the code, to tell the answer belongs to this request.</param>
    /// <returns>The address to open in the user's browser.</returns>
    public Uri BuildAuthorizationUrl(string state)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        return new Uri(
            $"https://my-shop.fourthwall.com/admin/platform-apps/{Uri.EscapeDataString(_options.ClientId)}/connect"
                + $"?redirect_uri={Uri.EscapeDataString(_options.RedirectUri.OriginalString)}"
                + $"&state={Uri.EscapeDataString(state)}"
        );
    }

    /// <summary>Exchanges the code Fourthwall returned the user with for tokens.</summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The tokens.</returns>
    /// <exception cref="HttpRequestException">Fourthwall refused the code.</exception>
    public Task<FourthwallToken> ExchangeCodeAsync(
        string code,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return RequestAsync(
            [
                new("grant_type", "authorization_code"),
                new("code", code),
                new("redirect_uri", _options.RedirectUri.OriginalString),
            ],
            cancellationToken
        );
    }

    /// <summary>Gets new tokens for an expired or expiring access token. Run one refresh at a time.</summary>
    /// <param name="refreshToken">The newest refresh token.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The new tokens, with a new refresh token.</returns>
    /// <exception cref="HttpRequestException">Fourthwall refused the refresh token; the user must sign in again.</exception>
    public Task<FourthwallToken> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);
        return RequestAsync(
            [new("grant_type", "refresh_token"), new("refresh_token", refreshToken)],
            cancellationToken
        );
    }

    private async Task<FourthwallToken> RequestAsync(
        IEnumerable<KeyValuePair<string, string>> form,
        CancellationToken cancellationToken
    )
    {
        using HttpResponseMessage response = await PostAsync(
                _tokenEndpoint,
                form,
                cancellationToken
            )
            .ConfigureAwait(false);
        FourthwallTokenAnswer answer = await response
            .Content.ReadFromJsonAsync(
                FourthwallJsonSerializerContext.Default.FourthwallTokenAnswer,
                cancellationToken
            )
            .ConfigureAwait(false)
            ?? throw new JsonException("Fourthwall answered the token request with null.");
        return new FourthwallToken
        {
            AccessToken = answer.AccessToken,
            RefreshToken = answer.RefreshToken,
            ExpiresAt = _time.GetUtcNow().AddSeconds(answer.ExpiresInSeconds),
        };
    }

    private async Task<HttpResponseMessage> PostAsync(
        Uri address,
        IEnumerable<KeyValuePair<string, string>> form,
        CancellationToken cancellationToken
    )
    {
        using FormUrlEncodedContent content = new([
            .. form,
            new("client_id", _options.ClientId),
            new("client_secret", _options.ClientSecret),
        ]);
        HttpResponseMessage response = await _httpClient
            .PostAsync(address, content, cancellationToken)
            .ConfigureAwait(false);
        return response.EnsureSuccessStatusCode();
    }
}
