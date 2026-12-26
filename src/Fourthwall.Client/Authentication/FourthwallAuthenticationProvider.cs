using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;

namespace Fourthwall.Client.Authentication;

/// <summary>Signs each request in with the client's credentials.</summary>
/// <param name="credentials">The credentials.</param>
internal sealed class FourthwallAuthenticationProvider(FourthwallCredentials credentials)
    : IAuthenticationProvider
{
    /// <inheritdoc/>
    public async Task AuthenticateRequestAsync(
        RequestInformation request,
        Dictionary<string, object>? additionalAuthenticationContext = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        string authorization = await credentials
            .GetAuthorizationAsync(cancellationToken)
            .ConfigureAwait(false);
        _ = request.Headers.TryAdd("Authorization", authorization);
    }
}
