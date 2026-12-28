// <copyright file="WorkspaceGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Security.Cryptography;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Infrastructure.CollaborationWorkspace;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FatturaFacile.UnitTests.CollaborationWorkspace;

/// <summary>The provider clients and the state store of the collaboration workspace.</summary>
public sealed class WorkspaceGatewayTests
{
    private const string Nonce = "nonce-1";

    /// <summary>A Google code becomes an identity only with a trustworthy token of a company domain.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Google_VerifiesTheIdentityToken()
    {
        using var rsa = RSA.Create(2048);
        var claims = new Dictionary<string, object>(StringComparer.Ordinal) { ["sub"] = "42", ["hd"] = "acme.ch", ["nonce"] = Nonce, ["email"] = "a@acme.ch", ["email_verified"] = true };
        var good = Sign(rsa, "https://accounts.google.com", "google-client", claims);

        var accepted = await ExchangeGoogleAsync(rsa, good, Nonce);
        var wrongNonce = await ExchangeGoogleAsync(rsa, good, "other");
        var wrongIssuer = await ExchangeGoogleAsync(rsa, Sign(rsa, "https://evil.example", "google-client", claims), Nonce);
        var wrongAudience = await ExchangeGoogleAsync(rsa, Sign(rsa, "https://accounts.google.com", "someone", claims), Nonce);
        _ = claims.Remove("hd");
        var consumer = await ExchangeGoogleAsync(rsa, Sign(rsa, "https://accounts.google.com", "google-client", claims), Nonce);

        Assert.Equal("acme.ch", accepted!.WorkspaceId);
        Assert.Equal("42", accepted.ExternalUserId);
        Assert.Equal("a@acme.ch", accepted.ExternalEmail);
        Assert.Equal("r", accepted.UserTokens["refresh_token"]);
        Assert.Null(wrongNonce);
        Assert.Null(wrongIssuer);
        Assert.Null(wrongAudience);
        Assert.Null(consumer);
    }

    /// <summary>A Microsoft token carries the directory and the person; a refused or unreachable provider yields nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Microsoft_ReadsTheDirectory()
    {
        using var rsa = RSA.Create(2048);
        const string Directory = "11111111-1111-1111-1111-111111111111";
        var claims = new Dictionary<string, object>(StringComparer.Ordinal) { ["tid"] = Directory, ["oid"] = "p1", ["nonce"] = Nonce };
        var token = Sign(rsa, $"https://login.microsoftonline.com/{Directory}/v2.0", "ms-client", claims);
        var exchange = new WorkspaceOAuthExchange(WorkspacePlatforms.Teams, OAuthPurposes.Workspace, "c", Nonce);
        var gateway = OAuth(request => request.RequestUri!.AbsolutePath switch
        {
            var p when p.EndsWith("/token", StringComparison.Ordinal) => Json($$"""{"access_token":"a","id_token":"{{token}}"}"""),
            var p when p.EndsWith("/keys", StringComparison.Ordinal) => Json(Jwks(rsa)),
            _ => Json(/*lang=json,strict*/ """{"value":[{"displayName":"Acme"}]}"""),
        });
        var down = OAuth(_ => throw new HttpRequestException("down"));

        var result = await gateway.ExchangeAsync(exchange, CancellationToken.None);
        var nothing = await down.ExchangeAsync(exchange, CancellationToken.None);

        Assert.Equal(Directory, result!.WorkspaceId);
        Assert.Equal("Acme", result.WorkspaceName);
        Assert.Equal("p1", result.ExternalUserId);
        Assert.Empty(result.UserTokens);
        Assert.Null(nothing);
    }

    /// <summary>A Slack workspace consent keeps the bot token; a refusal yields nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Slack_KeepsTheBotToken()
    {
        var exchange = new WorkspaceOAuthExchange(WorkspacePlatforms.Slack, OAuthPurposes.Workspace, "c", Nonce);
        var accepting = OAuth(_ => Json(/*lang=json,strict*/ """{"ok":true,"access_token":"xoxb","bot_user_id":"B","team":{"id":"T1","name":"Acme"},"authed_user":{"id":"U"}}"""));
        var refusing = OAuth(_ => Json(/*lang=json,strict*/ """{"ok":false,"error":"invalid_code"}"""));
        var identity = new WorkspaceOAuthExchange(WorkspacePlatforms.Slack, OAuthPurposes.Identity, "c", Nonce);

        var result = await accepting.ExchangeAsync(exchange, CancellationToken.None);
        var refused = await refusing.ExchangeAsync(exchange, CancellationToken.None);
        var noToken = await refusing.ExchangeAsync(identity, CancellationToken.None);

        Assert.Equal("T1", result!.WorkspaceId);
        Assert.Equal("xoxb", result.WorkspaceTokens["bot_access_token"]);
        Assert.Null(refused);
        Assert.Null(noToken);
    }

    /// <summary>Slack and Teams health and channels report failures without leaking them as successes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Chat_ChecksAndListsChannels()
    {
        var slack = new WorkspaceConnection(WorkspacePlatforms.Slack, "T1", new Dictionary<string, string>(StringComparer.Ordinal) { ["bot_access_token"] = "xoxb" });
        var bare = slack with { Tokens = new Dictionary<string, string>(StringComparer.Ordinal) };
        var teams = new WorkspaceConnection(WorkspacePlatforms.Teams, "dir", bare.Tokens);
        var ok = Chat(request => request.RequestUri!.AbsolutePath switch
        {
            var p when p.EndsWith("/token", StringComparison.Ordinal) => Json(/*lang=json,strict*/ """{"access_token":"a"}"""),
            var p when p.EndsWith("/groups", StringComparison.Ordinal) => Json(/*lang=json,strict*/ """{"value":[{"id":"g","displayName":"Sales"}]}"""),
            var p when p.EndsWith("/channels", StringComparison.Ordinal) => Json(/*lang=json,strict*/ """{"value":[{"id":"c1","displayName":"General"}]}"""),
            _ => Json(/*lang=json,strict*/ """{"ok":true,"channels":[{"id":"C1","name":"general"}]}"""),
        });
        var failing = Chat(_ => Json(/*lang=json,strict*/ """{"ok":false,"error":"invalid_auth"}""", HttpStatusCode.Unauthorized));

        Assert.Null(await ok.CheckAsync(slack, CancellationToken.None));
        Assert.Null(await ok.CheckAsync(teams, CancellationToken.None));
        Assert.NotNull(await ok.CheckAsync(bare, CancellationToken.None));
        Assert.Contains("invalid_auth", await failing.CheckAsync(slack, CancellationToken.None), StringComparison.Ordinal);
        Assert.NotNull(await failing.CheckAsync(teams, CancellationToken.None));
        Assert.Equal("#general", Assert.Single(await ok.ChannelsAsync(slack, CancellationToken.None)).Name);
        Assert.Equal("Sales / General", Assert.Single(await ok.ChannelsAsync(teams, CancellationToken.None)).Name);
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => failing.ChannelsAsync(slack, CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => failing.ChannelsAsync(bare, CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => failing.ChannelsAsync(teams, CancellationToken.None));
    }

    /// <summary>A state is taken once.</summary>
    [Fact]
    public void State_IsSingleUse()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new MemoryWorkspaceOAuthStateStore(cache);
        var binding = new WorkspaceOAuthState(Guid.NewGuid(), Guid.NewGuid(), WorkspacePlatforms.Slack, OAuthPurposes.Identity, Nonce);

        store.Put("s", binding, TimeSpan.FromMinutes(1));

        Assert.Equal(binding, store.Take("s"));
        Assert.Null(store.Take("s"));
    }

    /// <summary>Consent addresses escape their values and follow the platform and purpose.</summary>
    [Fact]
    public void AuthorizeUrls_FollowPlatformAndPurpose()
    {
        var urls = new WorkspaceAuthorizeUrls(Options.Create(Settings()));

        Assert.Contains("prompt=consent", urls.Build(WorkspacePlatforms.Teams, OAuthPurposes.Workspace, "s", "n"), StringComparison.Ordinal);
        Assert.Contains("prompt=select_account", urls.Build(WorkspacePlatforms.Teams, OAuthPurposes.Identity, "s", "n"), StringComparison.Ordinal);
        Assert.StartsWith("https://slack.com/oauth/v2/authorize?", urls.Build(WorkspacePlatforms.Slack, OAuthPurposes.Workspace, "s", "n"), StringComparison.Ordinal);
        Assert.StartsWith("https://slack.com/openid/connect/authorize?", urls.Build(WorkspacePlatforms.Slack, OAuthPurposes.Identity, "s", "n"), StringComparison.Ordinal);
        Assert.Contains("state=a%26b", urls.Build(WorkspacePlatforms.Google, OAuthPurposes.Identity, "a&b", "n"), StringComparison.Ordinal);
        Assert.True(urls.IsConfigured(WorkspacePlatforms.Google));
        Assert.False(urls.IsConfigured("other"));
        Assert.Equal(WorkspacePlatforms.Teams, WorkspacePlatforms.Parse("TEAMS"));
        Assert.Null(WorkspacePlatforms.Parse("icq"));
    }

    private static CollaborationWorkspaceOptions Settings() => new()
    {
        Slack = new SlackAppOptions { ClientId = "slack-client", ClientSecret = "s" },
        Teams = new MicrosoftAppOptions { ClientId = "ms-client", ClientSecret = "s" },
        Google = new GoogleAppOptions { ClientId = "google-client", ClientSecret = "s" },
    };

    private static string Sign(RSA rsa, string issuer, string audience, Dictionary<string, object> claims) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            Claims = claims,
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(new RsaSecurityKey(rsa) { KeyId = "k1" }, SecurityAlgorithms.RsaSha256),
        });

    private static string Jwks(RSA rsa)
    {
        var key = rsa.ExportParameters(includePrivateParameters: false);
        return $$"""{"keys":[{"kty":"RSA","use":"sig","kid":"k1","n":"{{Base64UrlEncoder.Encode(key.Modulus)}}","e":"{{Base64UrlEncoder.Encode(key.Exponent)}}"}]}""";
    }

    private static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) => new(status) { Content = new StringContent(body) };

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP014:Use a single instance of HttpClient", Justification = "A test double without sockets.")]
    private static WorkspaceProviderHttp Http(Func<HttpRequestMessage, HttpResponseMessage> respond)
    {
        var clients = new Mock<IHttpClientFactory>();
        _ = clients.Setup(c => c.CreateClient(WorkspaceProviderHttp.ClientName)).Returns(() => new HttpClient(new StubHandler(respond)));
        return new WorkspaceProviderHttp(clients.Object);
    }

    private static WorkspaceOAuthGateway OAuth(Func<HttpRequestMessage, HttpResponseMessage> respond) => new(Http(respond), Options.Create(Settings()));

    private static WorkspaceChatGateway Chat(Func<HttpRequestMessage, HttpResponseMessage> respond) => new(Http(respond), Options.Create(Settings()));

    private static Task<WorkspaceOAuthResult?> ExchangeGoogleAsync(RSA rsa, string token, string nonce) =>
        OAuth(request => request.Method == HttpMethod.Post
                ? Json($$"""{"access_token":"a","refresh_token":"r","expires_in":60,"id_token":"{{token}}"}""")
                : Json(Jwks(rsa)))
            .ExchangeAsync(new WorkspaceOAuthExchange(WorkspacePlatforms.Google, OAuthPurposes.Identity, "c", nonce), CancellationToken.None);

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(respond(request));
    }
}
