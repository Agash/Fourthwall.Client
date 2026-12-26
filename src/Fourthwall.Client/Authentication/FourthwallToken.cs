using System.Text.Json.Serialization;

namespace Fourthwall.Client.Authentication;

/// <summary>What Fourthwall answers a sign-in or a refresh with.</summary>
public sealed record FourthwallToken
{
    /// <summary>Gets the token requests are signed in with.</summary>
    [JsonPropertyName("access_token")]
    public required string AccessToken { get; init; }

    /// <summary>Gets the token that gets the next one. A refresh returns a new one: store it.</summary>
    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; init; }

    /// <summary>Gets the seconds until the access token expires.</summary>
    [JsonPropertyName("expires_in")]
    public required int ExpiresInSeconds { get; init; }

    /// <summary>Gets when the access token expires, by the clock of <see cref="FourthwallOAuthClient"/>.</summary>
    [JsonIgnore]
    public DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Returns the token without its secrets.</summary>
    /// <returns>When it expires.</returns>
    public override string ToString() =>
        $"{nameof(FourthwallToken)} {{ ExpiresAt = {ExpiresAt:O} }}";
}
