using Fourthwall.Client.Authentication;
using Fourthwall.Client.Generated;
using Fourthwall.Client.Generated.Membership;
using Fourthwall.Client.Generated.Storefront;

namespace Fourthwall.Client.Abstractions;

/// <summary>Creates clients for Fourthwall's APIs. Clients are cheap: create one per use or keep it.</summary>
public interface IFourthwallClientFactory
{
    /// <summary>A client for the Platform API: orders, products, promotions, webhooks and the rest of a shop.</summary>
    /// <param name="credentials">The shop's credentials.</param>
    /// <returns>The client.</returns>
    FourthwallApiClient CreatePlatformClient(FourthwallCredentials credentials);

    /// <summary>A client for the Membership API: members, tiers and posts.</summary>
    /// <param name="credentials">The shop's credentials.</param>
    /// <returns>The client.</returns>
    FourthwallMembershipClient CreateMembershipClient(FourthwallCredentials credentials);

    /// <summary>A client for the Storefront API: what visitors of a shop see, and their carts.</summary>
    /// <param name="storefrontToken">The shop's public storefront token.</param>
    /// <returns>The client.</returns>
    FourthwallStorefrontClient CreateStorefrontClient(string storefrontToken);
}
