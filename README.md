# Fourthwall.Client

[![NuGet](https://img.shields.io/nuget/v/Fourthwall.Client.svg?include_prereleases)](https://www.nuget.org/packages/Fourthwall.Client/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

[Fourthwall](https://docs.fourthwall.com/)'s APIs and webhooks for .NET.

| Package | Holds |
| --- | --- |
| `Fourthwall.Client` | Sign-in, the client factory, the webhook handler and its events. |
| `Fourthwall.Client.Generated` | The clients of the Platform, Membership and Storefront APIs, generated from Fourthwall's contracts. |
| `Fourthwall.Client.AspNetCore` | `MapFourthwallWebhook` for ASP.NET Core. |
| `Fourthwall.Client.DependencyInjection` | `AddFourthwallClient` for the service collection. |

All run on .NET 11 and .NET 10 and are ready for Native AOT.

## Call the APIs

`AddFourthwallClient` registers `IFourthwallClientFactory`:

```csharp
builder.Services.AddFourthwallClient();

FourthwallCredentials credentials = FourthwallCredentials.ForShop("api-user", "api-password");
FourthwallApiClient platform = factory.CreatePlatformClient(credentials);
FourthwallMembershipClient membership = factory.CreateMembershipClient(credentials);
FourthwallStorefrontClient storefront = factory.CreateStorefrontClient("storefront-token");

var webhooks = await platform.OpenApi.V10.Webhooks.GetAsync();
```

- `ForShop` takes the API user of one shop, from its dashboard under Settings, For developers.
- `ForToken` takes an access token, or a function that returns the current one.

An app that other shops install signs in with `FourthwallOAuthClient`: send the user to `BuildAuthorizationUrl(state)`,
pass the returned code to `ExchangeCodeAsync`, and call `RefreshAsync` before `ExpiresAt`. A refresh returns a new refresh
token; store it.

All requests go through the `IHttpClientFactory` client named `FourthwallClientFactory.HttpClientName`, where you can add a
proxy or handlers. Fourthwall allows 100 requests in 10 seconds per shop.

## Receive webhooks

```csharp
FourthwallWebhookOptions options = new() { SigningSecret = builder.Configuration["Fourthwall:SigningSecret"] };
app.MapFourthwallWebhook("/webhooks/fourthwall", options, (received, context, ct) =>
{
    if (received is FourthwallDonationWebhookEvent donation)
    {
        Console.WriteLine($"{donation.Data.Username}: {donation.Data.Message}");
    }

    return Task.CompletedTask;
});
```

- Every event Fourthwall documents has its own record; the names are in `FourthwallWebhookEventType`. The membership
  post, series, tag and tier events have no documented payload: they arrive as `FourthwallUnknownWebhookEvent` with
  their data, like any type added later.
- The signing secret of a shop is in its dashboard under Settings, For developers. For the webhook of a platform app set
  `SignatureMode` to `PlatformAppWebhook` and `SigningSecret` to the app's HMAC key.
- Without a secret the handler throws. `RequireValidSignature = false` accepts unsigned deliveries, for a test; the
  result's `IsAuthenticated` then says whether the signature matched.

What Fourthwall does with your answer:

- It waits 5 seconds, so queue long work.
- A timeout and a 4xx or 5xx answer are retried four times, after 1 minute, 10 minutes, 1 hour and 3 hours.
  `410 Gone` deletes the webhook instead.
- A delivery can arrive twice, with the same `Id`, and later than a newer one.
- The API lists events for 30 days, which recovers missed ones.

Outside ASP.NET Core, read the request into a `WebhookRequest` and call `FourthwallWebhookHandler.HandleAsync`.

## Development

```bash
dotnet test --solution Fourthwall.Client.slnx
scripts/regenerate-clients.sh
```

`regenerate-clients.sh` downloads Fourthwall's contracts, corrects them with `scripts/patch-openapi.cs` (unions, free-form
maps and dates the generator cannot read as published) and generates the clients. `--offline` uses the contracts in
`specs/`.

[The sample](samples/Fourthwall.Client.Sample) prints every webhook.
