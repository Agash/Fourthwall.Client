namespace Fourthwall.Client.Authentication;

/// <summary>The tokens of one shop. They are secrets; <see cref="ToString"/> leaves them out.</summary>
public sealed record FourthwallToken
{
    /// <summary>Gets the token requests are signed in with.</summary>
    public required string AccessToken { get; init; }

    /// <summary>Gets the token that gets the next one. A refresh returns a new one: store it.</summary>
    public required string RefreshToken { get; init; }

    /// <summary>Gets when the access token expires, by the clock of <see cref="FourthwallOAuthClient"/>.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Returns the token without its secrets.</summary>
    /// <returns>When it expires.</returns>
    public override string ToString() =>
        $"{nameof(FourthwallToken)} {{ ExpiresAt = {ExpiresAt:O} }}";
}
