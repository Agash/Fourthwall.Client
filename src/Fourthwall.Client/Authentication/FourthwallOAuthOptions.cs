namespace Fourthwall.Client.Authentication;

/// <summary>A platform app that several shops can connect.</summary>
public sealed record FourthwallOAuthOptions
{
    /// <summary>Gets the app's client ID.</summary>
    public required string ClientId { get; init; }

    /// <summary>Gets the app's client secret.</summary>
    public required string ClientSecret { get; init; }

    /// <summary>Gets the address Fourthwall returns the user to, exactly as registered for the app.</summary>
    public required Uri RedirectUri { get; init; }

    /// <summary>Returns the options without the secret.</summary>
    /// <returns>The client ID and redirect address.</returns>
    public override string ToString() =>
        $"{nameof(FourthwallOAuthOptions)} {{ ClientId = {ClientId}, RedirectUri = {RedirectUri} }}";
}
