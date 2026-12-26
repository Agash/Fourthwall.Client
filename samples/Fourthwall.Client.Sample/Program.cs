// Prints every Fourthwall webhook. README.md beside this file says how to run it.
using System.Globalization;
using Fourthwall.Client.AspNetCore;
using Fourthwall.Client.DependencyInjection;
using Fourthwall.Client.Events;
using Fourthwall.Client.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddFourthwallClient();
await using WebApplication app = builder.Build();

string Setting(string key) =>
    app.Configuration[key]
    ?? throw new InvalidOperationException(
        $"Set {key} first: dotnet user-secrets set \"{key}\" \"<value>\""
    );

FourthwallWebhookOptions options = new() { SigningSecret = Setting("Fourthwall:SigningSecret") };
app.MapFourthwallWebhook("/webhooks/fourthwall", options, (received, context, cancellationToken) =>
    Console.Out.WriteLineAsync(Describe(received).AsMemory(), cancellationToken)
);
await app.RunAsync();

static string Describe(FourthwallWebhookEvent received) =>
    received switch
    {
        FourthwallDonationWebhookEvent donation => string.Create(
            CultureInfo.InvariantCulture,
            $"{donation.Data.Username} donated {donation.Data.Amounts?.Total?.Value} {donation.Data.Amounts?.Total?.Currency}: {donation.Data.Message}"
        ),
        _ => $"{received.Type}: {received.RawData}",
    };
