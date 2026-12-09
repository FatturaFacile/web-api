// <copyright file="OidcClientsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.Iam.Sso;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class OidcClientsTests
{
    private const string Issuer = "https://idp.test";

    private static readonly RSA Key = RSA.Create(2048);

    [Fact]
    public async Task Discovery_ReadsTheEndpoints_AndToleratesATrailingSlash()
    {
        var client = Discovery(Json(DiscoveryJson(Issuer + "/")));

        var document = await client.DiscoverAsync(Issuer + "/", CancellationToken.None);

        Assert.Equal("https://idp.test/authorize", document.AuthorizationEndpoint);
        Assert.Equal("https://idp.test/logout", document.EndSessionEndpoint);
    }

    [Fact]
    public async Task Discovery_CallsTheWellKnownUrl()
    {
        var handler = new RoutedHttpHandler(_ => Json(DiscoveryJson(Issuer)));
        using var http = Http(handler);

        _ = await new OidcDiscoveryClient(http).DiscoverAsync(Issuer, CancellationToken.None);

        Assert.Equal("GET https://idp.test/.well-known/openid-configuration", Assert.Single(handler.Requests));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"issuer":"https://other.test","authorization_endpoint":"https://idp.test/a","token_endpoint":"https://idp.test/t","jwks_uri":"https://idp.test/j"}""")]
    [InlineData(/*lang=json,strict*/ """{"issuer":"https://idp.test","token_endpoint":"https://idp.test/t","jwks_uri":"https://idp.test/j"}""")]
    [InlineData(/*lang=json,strict*/ """{"issuer":"https://idp.test","authorization_endpoint":"http://idp.test/a","token_endpoint":"https://idp.test/t","jwks_uri":"https://idp.test/j"}""")]
    [InlineData("not json")]
    public async Task Discovery_RefusesInvalidDocuments(string body)
    {
        var client = Discovery(Json(body));

        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => client.DiscoverAsync(Issuer, CancellationToken.None));
    }

    [Fact]
    public async Task Discovery_RefusesFailuresAndInsecureIssuers()
    {
        var failing = Discovery(new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var unreachable = new OidcDiscoveryClient(Http(new RoutedHttpHandler(_ => throw new HttpRequestException("down"))));
        var plain = Discovery(Json(DiscoveryJson(Issuer)));

        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => failing.DiscoverAsync(Issuer, CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => unreachable.DiscoverAsync(Issuer, CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => plain.DiscoverAsync("http://idp.test", CancellationToken.None));
    }

    [Fact]
    public async Task Exchange_ValidatesTheIdTokenAndReturnsTheIdentity()
    {
        var handler = TokenHandler(Token(), HttpStatusCode.OK);
        var client = new OidcTokenClient(Http(handler));

        var identity = await client.ExchangeAsync(Exchange(), CancellationToken.None);

        Assert.Equal("jane@example.test", identity.Email);
        Assert.Equal("Jane", identity.Name);
        Assert.Equal(["finance", "staff"], identity.Roles);
        Assert.Contains("client_secret=secret", handler.LastBody ?? string.Empty, StringComparison.Ordinal);
        Assert.Contains("code_verifier=verifier", handler.LastBody ?? string.Empty, StringComparison.Ordinal);
        Assert.Null(handler.LastAuthorization);
    }

    [Fact]
    public async Task Exchange_SupportsBasicClientAuthentication_AndNoRoleClaim()
    {
        var handler = TokenHandler(Token(), HttpStatusCode.OK);
        var client = new OidcTokenClient(Http(handler));

        var identity = await client.ExchangeAsync(Exchange() with { AuthMethod = "client_secret_basic", RoleClaim = null, CodeVerifier = null }, CancellationToken.None);

        Assert.Empty(identity.Roles);
        Assert.Equal("Basic", handler.LastAuthorization?.Scheme);
        Assert.DoesNotContain("client_secret", handler.LastBody ?? string.Empty, StringComparison.Ordinal);
        Assert.DoesNotContain("code_verifier", handler.LastBody ?? string.Empty, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("nonce")]
    [InlineData("audience")]
    [InlineData("issuer")]
    [InlineData("expired")]
    [InlineData("unverified")]
    [InlineData("noemail")]
    [InlineData("hmac")]
    [InlineData("foreignkey")]
    public async Task Exchange_RefusesTokensThatCannotBeTrusted(string flaw)
    {
        var client = new OidcTokenClient(Http(TokenHandler(Token(flaw), HttpStatusCode.OK)));

        var error = await Assert.ThrowsAsync<BadRequestException>(() => client.ExchangeAsync(Exchange(), CancellationToken.None));

        Assert.Equal(OidcTokenClient.InvalidTokenCode, error.Code);
    }

    [Fact]
    public async Task Exchange_ReportsProviderFailures()
    {
        var rejected = new OidcTokenClient(Http(TokenHandler(Token(), HttpStatusCode.BadRequest)));
        var down = new OidcTokenClient(Http(TokenHandler(Token(), HttpStatusCode.BadGateway)));
        var noToken = new OidcTokenClient(Http(new RoutedHttpHandler(request => request.Method == HttpMethod.Post ? Json(/*lang=json,strict*/ """{"access_token":"x"}""") : Json("{}"))));
        var notJson = new OidcTokenClient(Http(new RoutedHttpHandler(_ => Json("<html/>"))));
        var noKeys = new OidcTokenClient(Http(new RoutedHttpHandler(request => request.Method == HttpMethod.Post ? Json(IdTokenBody(Token())) : new HttpResponseMessage(HttpStatusCode.NotFound))));
        var badKeys = new OidcTokenClient(Http(new RoutedHttpHandler(request => request.Method == HttpMethod.Post ? Json(IdTokenBody(Token())) : Json("not json"))));

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => rejected.ExchangeAsync(Exchange(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => down.ExchangeAsync(Exchange(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => noToken.ExchangeAsync(Exchange(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => notJson.ExchangeAsync(Exchange(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => noKeys.ExchangeAsync(Exchange(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BadRequestException>(() => badKeys.ExchangeAsync(Exchange(), CancellationToken.None));
    }

    [Fact]
    public async Task SamlMetadataClient_DownloadsOverHttpsOnly()
    {
        var ok = new SamlMetadataClient(Http(new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<xml/>") })));
        var failing = new SamlMetadataClient(Http(new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound))));

        Assert.Equal("<xml/>", await ok.FetchAsync("https://idp.test/metadata", CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => failing.FetchAsync("https://idp.test/metadata", CancellationToken.None));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => ok.FetchAsync("http://idp.test/metadata", CancellationToken.None));
    }

    [Fact]
    public async Task UnavailableValidator_RefusesEveryResponse()
    {
        var context = new Application.Iam.Saml.SamlResponseContext(
            "r",
            "e",
            [],
            new Application.Iam.Saml.SamlServiceProviderUrls("a", "b", "c", "d"),
            "id",
            null,
            null,
            null);

        var error = await Assert.ThrowsAsync<ServiceUnavailableException>(() => new UnavailableSamlResponseValidator().ValidateAsync(context, CancellationToken.None));

        Assert.Equal(UnavailableSamlResponseValidator.UnavailableCode, error.Code);
    }

    [Fact]
    public async Task StateStore_IsSingleUse()
    {
        using var cache = new Microsoft.Extensions.Caching.Memory.MemoryCache(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());
        var store = new MemorySsoStateStore(cache);
        var state = new SsoLoginState(SsoLoginState.OidcKind, Guid.NewGuid(), "nonce", "verifier");
        await store.SaveAsync("key", state, TimeSpan.FromMinutes(1), CancellationToken.None);

        var first = await store.TakeAsync("key", CancellationToken.None);
        var second = await store.TakeAsync("key", CancellationToken.None);
        var unknown = await store.TakeAsync("other", CancellationToken.None);

        Assert.Equal(state, first);
        Assert.Null(second);
        Assert.Null(unknown);
    }

    [Theory]
    [InlineData("8.8.8.8", true)]
    [InlineData("2606:4700:4700::1111", true)]
    [InlineData("127.0.0.1", false)]
    [InlineData("::1", false)]
    [InlineData("10.1.2.3", false)]
    [InlineData("172.16.0.1", false)]
    [InlineData("172.32.0.1", true)]
    [InlineData("192.168.1.1", false)]
    [InlineData("169.254.169.254", false)]
    [InlineData("100.64.0.1", false)]
    [InlineData("0.0.0.0", false)]
    [InlineData("198.18.0.1", false)]
    [InlineData("224.0.0.1", false)]
    [InlineData("fe80::1", false)]
    [InlineData("fc00::1", false)]
    [InlineData("ff02::1", false)]
    [InlineData("::ffff:10.0.0.1", false)]
    [InlineData("::ffff:8.8.8.8", true)]
    public void AddressGuard_AllowsPublicAddressesOnly(string address, bool expected) =>
        Assert.Equal(expected, OutboundAddressGuard.IsPublic(IPAddress.Parse(address)));

    [Fact]
    public void HandlerFactory_BuildsAGuardedHandler() =>
        Assert.IsType<SocketsHttpHandler>(SsoHttpHandlerFactory.Create(new SsoHttpOptions()), exactMatch: false);

    private static HttpClient Http(HttpMessageHandler handler) =>
#pragma warning disable IDISP014 // The test client lives as long as the test.
        new(handler);
#pragma warning restore IDISP014

    private static OidcDiscoveryClient Discovery(HttpResponseMessage response) => new(Http(new RoutedHttpHandler(_ => response)));

    private static string DiscoveryJson(string issuer) =>
        JsonSerializer.Serialize(new
        {
            issuer,
            authorization_endpoint = "https://idp.test/authorize",
            token_endpoint = "https://idp.test/token",
            jwks_uri = "https://idp.test/keys",
            end_session_endpoint = "https://idp.test/logout",
        });

    private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static string IdTokenBody(string token) => JsonSerializer.Serialize(new { id_token = token, token_type = "Bearer" });

    private static string Jwks()
    {
        var parameters = Key.ExportParameters(includePrivateParameters: false);
        return JsonSerializer.Serialize(new { keys = new[] { new { kty = "RSA", kid = "k1", use = "sig", alg = "RS256", n = Base64UrlEncoder.Encode(parameters.Modulus), e = Base64UrlEncoder.Encode(parameters.Exponent) } } });
    }

    private static RoutedHttpHandler TokenHandler(string token, HttpStatusCode tokenStatus) =>
        new(request => request.Method == HttpMethod.Post
            ? new HttpResponseMessage(tokenStatus) { Content = new StringContent(IdTokenBody(token), Encoding.UTF8, "application/json") }
            : Json(Jwks()));

    private static OidcExchangeRequest Exchange() =>
        new(Issuer, "https://idp.test/token", "https://idp.test/keys", "client", "secret", "client_secret_post", "https://app.test/cb", "code", "verifier", "nonce-1", "groups");

    private static string Token(string? flaw = null)
    {
        var claims = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["nonce"] = string.Equals(flaw, "nonce", StringComparison.Ordinal) ? "other" : "nonce-1",
            ["name"] = "Jane",
            ["groups"] = new[] { "finance", "staff" },
        };
        if (!string.Equals(flaw, "noemail", StringComparison.Ordinal))
        {
            claims["email"] = "jane@example.test";
        }

        if (string.Equals(flaw, "unverified", StringComparison.Ordinal))
        {
            claims["email_verified"] = false;
        }

        using var foreign = RSA.Create(2048);
        var signing = flaw switch
        {
            "hmac" => new SigningCredentials(new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32)) { KeyId = "k1" }, SecurityAlgorithms.HmacSha256),
            "foreignkey" => new SigningCredentials(new RsaSecurityKey(foreign) { KeyId = "k1" }, SecurityAlgorithms.RsaSha256),
            _ => new SigningCredentials(new RsaSecurityKey(Key) { KeyId = "k1" }, SecurityAlgorithms.RsaSha256),
        };
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = string.Equals(flaw, "issuer", StringComparison.Ordinal) ? "https://evil.test" : Issuer,
            Audience = string.Equals(flaw, "audience", StringComparison.Ordinal) ? "someone-else" : "client",
            Claims = claims,
            NotBefore = DateTime.UtcNow.AddMinutes(string.Equals(flaw, "expired", StringComparison.Ordinal) ? -30 : -1),
            Expires = DateTime.UtcNow.AddMinutes(string.Equals(flaw, "expired", StringComparison.Ordinal) ? -20 : 10),
            SigningCredentials = signing,
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
