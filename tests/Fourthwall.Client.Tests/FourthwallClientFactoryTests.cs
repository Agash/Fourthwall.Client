using System.Globalization;
using System.Net;
using System.Text;
using Fourthwall.Client.Abstractions;
using Fourthwall.Client.Authentication;
using Fourthwall.Client.DependencyInjection;
using Fourthwall.Client.Generated;
using Fourthwall.Client.Generated.Membership.OpenApi.V11.Memberships.Posts;
using Microsoft.Extensions.DependencyInjection;

namespace Fourthwall.Client.Tests;

/// <summary>The clients as an app composes them: AddFourthwallClient with the HTTP client's primary handler swapped.</summary>
[TestClass]
public sealed class FourthwallClientFactoryTests(TestContext testContext)
{
    [TestMethod]
    public async Task CreatePlatformClient_ForAShop_SignsInWithTheApiUser()
    {
        using Composition app = new("{}");

        _ = await app
            .Factory.CreatePlatformClient(FourthwallCredentials.ForShop("user", "pass"))
            .OpenApi.V10.Webhooks.GetAsync(cancellationToken: testContext.CancellationToken);

        Assert.AreEqual(
            "Basic dXNlcjpwYXNz https://api.fourthwall.com/open-api/v1.0/webhooks",
            app.Fourthwall.Request
        );
    }

    [TestMethod]
    public async Task CreatePlatformClient_ForATokenSource_AsksForTheTokenOnEachRequest()
    {
        using Composition app = new("{}");
        int asked = 0;
        var credentials = FourthwallCredentials.ForToken(_ =>
            ValueTask.FromResult(string.Create(CultureInfo.InvariantCulture, $"token-{++asked}"))
        );
        FourthwallApiClient client = app.Factory.CreatePlatformClient(credentials);

        _ = await client.OpenApi.V10.Webhooks.GetAsync(
            cancellationToken: testContext.CancellationToken
        );
        _ = await client.OpenApi.V10.Webhooks.GetAsync(
            cancellationToken: testContext.CancellationToken
        );

        Assert.StartsWith("Bearer token-2 ", app.Fourthwall.Request);
    }

    // The contract does not say which post is which; patch-openapi.cs adds it.
    [TestMethod]
    public async Task MembershipPosts_AreReadAsTheirType()
    {
        using Composition app = new(
            """{"posts":[{"type":"Text","id":"p1","title":"Hello"},{"type":"Audio","id":"p2","title":"Song"}]}"""
        );

        PostsGetResponse? page = await app
            .Factory.CreateMembershipClient(FourthwallCredentials.ForToken("token"))
            .OpenApi.V11.Memberships.Posts.GetAsync(
                cancellationToken: testContext.CancellationToken
            );

        List<PostsGetResponse.PostsGetResponse_posts> posts = page?.Posts ?? [];
        Assert.HasCount(2, posts);
        string? first = posts[0].Text?.Title;
        string? second = posts[1].Audio?.Title;
        Assert.AreEqual("Hello", first);
        Assert.IsNull(posts[0].Audio);
        Assert.AreEqual("Song", second);
    }

    [TestMethod]
    public async Task CreateStorefrontClient_SendsTheTokenInTheAddress()
    {
        using Composition app = new("{}");

        _ = await app
            .Factory.CreateStorefrontClient("ptkn_1")
            .V1.Collections.GetAsync(cancellationToken: testContext.CancellationToken);

        Assert.AreEqual(
            " https://storefront-api.fourthwall.com/v1/collections?storefront_token=ptkn_1",
            app.Fourthwall.Request
        );
    }

    private sealed class Composition : IDisposable
    {
        private readonly ServiceProvider _services;

        public Composition(string body)
        {
            Fourthwall = new StubFourthwall(body);
            ServiceCollection services = new();
            _ = services.AddFourthwallClient();
            _ = services
                .AddHttpClient(FourthwallClientFactory.HttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => Fourthwall);
            _services = services.BuildServiceProvider();
            Factory = _services.GetRequiredService<IFourthwallClientFactory>();
        }

        public StubFourthwall Fourthwall { get; }

        public IFourthwallClientFactory Factory { get; }

        public void Dispose() => _services.Dispose();
    }

    private sealed class StubFourthwall(string body) : HttpMessageHandler
    {
        public string? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Request =
                $"{request.Headers.Authorization?.ToString()} {request.RequestUri?.AbsoluteUri}";
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                }
            );
        }
    }
}
