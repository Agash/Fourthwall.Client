using System.Text;

namespace Fourthwall.Client.Authentication;

/// <summary>What a request to Fourthwall is signed in with.</summary>
public sealed class FourthwallCredentials
{
    private readonly Func<CancellationToken, ValueTask<string>> _authorization;

    private FourthwallCredentials(Func<CancellationToken, ValueTask<string>> authorization) =>
        _authorization = authorization;

    /// <summary>The API user of one shop, from the shop's settings under "For developers".</summary>
    /// <param name="username">The API username.</param>
    /// <param name="password">The API password.</param>
    /// <returns>The credentials.</returns>
    public static FourthwallCredentials ForShop(string username, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        string value =
            $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"))}";
        return new FourthwallCredentials(_ => ValueTask.FromResult(value));
    }

    /// <summary>An access token from <see cref="FourthwallOAuthClient"/>.</summary>
    /// <param name="accessToken">The token.</param>
    /// <returns>The credentials.</returns>
    public static FourthwallCredentials ForToken(string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        return new FourthwallCredentials(_ => ValueTask.FromResult($"Bearer {accessToken}"));
    }

    /// <summary>Access tokens the app keeps current. It is asked before every request.</summary>
    /// <param name="accessToken">Returns a token that is valid now.</param>
    /// <returns>The credentials.</returns>
    public static FourthwallCredentials ForToken(
        Func<CancellationToken, ValueTask<string>> accessToken
    )
    {
        ArgumentNullException.ThrowIfNull(accessToken);
        return new FourthwallCredentials(async ct =>
            $"Bearer {await accessToken(ct).ConfigureAwait(false)}"
        );
    }

    /// <summary>The <c>Authorization</c> header of a request.</summary>
    /// <param name="cancellationToken">Cancels getting it.</param>
    /// <returns>The header's value.</returns>
    internal ValueTask<string> GetAuthorizationAsync(CancellationToken cancellationToken) =>
        _authorization(cancellationToken);
}
