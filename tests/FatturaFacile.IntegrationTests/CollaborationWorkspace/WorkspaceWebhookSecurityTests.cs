// <copyright file="WorkspaceWebhookSecurityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Infrastructure.CollaborationWorkspace;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>The Slack signature and the Bot Framework token.</summary>
public sealed class WorkspaceWebhookSecurityTests
{
    private const string Issuer = "https://api.botframework.com";

    private const string ServiceUrl = "https://smba.example.test/emea";

    private const string Metadata = /*lang=json,strict*/ """{"jwks_uri":"https://bot.example.test/keys"}""";

    private static readonly DateTimeOffset Now = new(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly byte[] SignedBody = Encoding.UTF8.GetBytes("payload=1");

    [Theory]
    [InlineData(0, true)]
    [InlineData(-300, true)]
    [InlineData(-301, false)]
    [InlineData(301, false)]
    public void VerifySlack_AcceptsOnlyRecentSignatures(int offset, bool expected)
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var timestamp = (Now.ToUnixTimeSeconds() + offset).ToString(CultureInfo.InvariantCulture);
        using var provider = Silent();

        var valid = Security(provider, cache).VerifySlack(Signature(timestamp), timestamp, SignedBody);

        Assert.Equal(expected, valid);
    }

    [Fact]
    public void VerifySlack_RefusesMissingOrWrongValues()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var provider = Silent();
        var security = Security(provider, cache);
        var timestamp = Now.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var settings = WorkspaceSettings.Create();
        settings.Slack.SigningSecret = " ";

        Assert.False(security.VerifySlack(signature: null, timestamp, SignedBody));
        Assert.False(security.VerifySlack(string.Empty, timestamp, SignedBody));
        Assert.False(security.VerifySlack(Signature(timestamp), timestamp: null, SignedBody));
        Assert.False(security.VerifySlack(Signature(timestamp), "soon", SignedBody));
        Assert.False(security.VerifySlack("v0=00", timestamp, SignedBody));
        Assert.False(security.VerifySlack(Signature(timestamp), timestamp, Encoding.UTF8.GetBytes("payload=2")));
        Assert.False(Security(provider, cache, settings).VerifySlack(Signature(timestamp), timestamp, SignedBody));
    }

    [Theory]
    [InlineData(ServiceUrl, ServiceUrl, true)]
    [InlineData(ServiceUrl + "/", "HTTPS://SMBA.example.test/emea", true)]
    [InlineData(ServiceUrl, "https://evil.example.test/emea", false)]
    [InlineData(ServiceUrl, null, false)]
    public async Task VerifyTeams_BindsTheTokenToTheServiceAddress(string vouched, string? serviceUrl, bool expected)
    {
        using var minter = new IdentityTokenMinter();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var provider = new ScriptedProviderHandler(BotAnswers(minter));
        var token = minter.Sign(Issuer, "ms-client", new Dictionary<string, object>(StringComparer.Ordinal) { ["serviceurl"] = vouched });

        var valid = await Security(provider, cache).VerifyTeamsAsync("Bearer " + token, serviceUrl, CancellationToken.None);

        Assert.Equal(expected, valid);
    }

    [Fact]
    public async Task VerifyTeams_ReadsTheKeysOnce()
    {
        using var minter = new IdentityTokenMinter();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var provider = new ScriptedProviderHandler(BotAnswers(minter));
        var security = Security(provider, cache);
        var unclaimed = minter.Sign(Issuer, "ms-client", new Dictionary<string, object>(StringComparer.Ordinal));
        var numeric = minter.Sign(Issuer, "ms-client", new Dictionary<string, object>(StringComparer.Ordinal) { ["serviceurl"] = 7 });
        var foreign = minter.Sign(Issuer, "someone", new Dictionary<string, object>(StringComparer.Ordinal) { ["serviceurl"] = ServiceUrl });

        Assert.False(await security.VerifyTeamsAsync("Bearer " + unclaimed, ServiceUrl, CancellationToken.None));
        Assert.False(await security.VerifyTeamsAsync("Bearer " + numeric, ServiceUrl, CancellationToken.None));
        Assert.False(await security.VerifyTeamsAsync("Bearer " + foreign, ServiceUrl, CancellationToken.None));
        Assert.False(await security.VerifyTeamsAsync("Bearer garbage", ServiceUrl, CancellationToken.None));
        Assert.Equal(2, provider.Requests.Count);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Basic abc")]
    public async Task VerifyTeams_WithoutABearerToken_CallsNothing(string? authorization)
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var provider = Silent();

        var valid = await Security(provider, cache).VerifyTeamsAsync(authorization, ServiceUrl, CancellationToken.None);

        Assert.False(valid);
        Assert.Empty(provider.Requests);
    }

    [Fact]
    public async Task VerifyTeams_NotConfigured_CallsNothing()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var provider = Silent();
        var settings = WorkspaceSettings.Create();
        settings.Teams.ClientId = string.Empty;

        var valid = await Security(provider, cache, settings).VerifyTeamsAsync("Bearer token", ServiceUrl, CancellationToken.None);

        Assert.False(valid);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable, Metadata, HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, "{}", HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"jwks_uri":"keys"}""", HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"jwks_uri":"ws://bot.example.test/keys"}""", HttpStatusCode.OK, "{}", 1)]
    [InlineData(HttpStatusCode.OK, Metadata, HttpStatusCode.NotFound, "{}", 2)]
    [InlineData(HttpStatusCode.OK, Metadata, HttpStatusCode.OK, "[]", 2)]
    public async Task VerifyTeams_WithoutKeys_Refuses(HttpStatusCode metadataStatus, string metadata, HttpStatusCode keysStatus, string keys, int requests)
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var provider = new ScriptedProviderHandler(request => request.Address.AbsolutePath.EndsWith("/openid", StringComparison.Ordinal)
            ? ScriptedProviderHandler.Answer(metadata, metadataStatus)
            : ScriptedProviderHandler.Answer(keys, keysStatus));

        var valid = await Security(provider, cache).VerifyTeamsAsync("Bearer token", ServiceUrl, CancellationToken.None);

        Assert.False(valid);
        Assert.Equal(requests, provider.Requests.Count);
    }

    [Fact]
    public void FirstSight_IsTrueOnce()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        using var provider = Silent();
        var security = Security(provider, cache);

        Assert.True(security.FirstSight("Ev1"));
        Assert.False(security.FirstSight("Ev1"));
        Assert.True(security.FirstSight("Ev2"));
    }

    private static string Signature(string timestamp) =>
        "v0=" + Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes("signing"), Encoding.UTF8.GetBytes("v0:" + timestamp + ":payload=1")));

    private static ScriptedProviderHandler Silent() => new(_ => ScriptedProviderHandler.Answer("{}"));

    private static Func<RecordedRequest, HttpResponseMessage> BotAnswers(IdentityTokenMinter minter) =>
        request => ScriptedProviderHandler.Answer(request.Address.AbsolutePath.EndsWith("/openid", StringComparison.Ordinal) ? Metadata : minter.KeySet);

    private static WorkspaceWebhookSecurity Security(ScriptedProviderHandler provider, IMemoryCache cache, CollaborationWorkspaceOptions? settings = null) =>
        new(new WorkspaceProviderHttp(provider), Options.Create(settings ?? WorkspaceSettings.Create()), cache, new FixedClock(Now));
}
