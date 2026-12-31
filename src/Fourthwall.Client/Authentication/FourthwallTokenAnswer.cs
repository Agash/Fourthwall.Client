using System.Text.Json.Serialization;

namespace Fourthwall.Client.Authentication;

/// <summary>What the token endpoint answers, as it is sent.</summary>
internal sealed record FourthwallTokenAnswer(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("refresh_token")] string RefreshToken,
    [property: JsonPropertyName("expires_in")] int ExpiresInSeconds
);
