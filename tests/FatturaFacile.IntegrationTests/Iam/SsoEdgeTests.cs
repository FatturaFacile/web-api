// <copyright file="SsoEdgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Infrastructure.Iam.Passkeys;
using FatturaFacile.Infrastructure.Iam.Sso;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FatturaFacile.IntegrationTests.Iam;

/// <summary>
/// The corners of single sign-on: incomplete answers of the provider, addresses that must not be called and the
/// one-time passkey ceremonies.
/// </summary>
public sealed class SsoEdgeTests
{
    private const string Issuer = "https://idp.test";

    private static readonly RSA Key = RSA.Create(2048);

    [Fact]
    public async Task ATokenWithoutNonceIsRefused_AndOneWithoutNameIsAccepted()
    {
        var nameless = new OidcTokenClient(Provider(Token("nonce-1")));
        var replayed = new OidcTokenClient(Provider(Token(nonce: null)));

        var identity = await nameless.ExchangeAsync(Exchange(), default);
        var error = await Assert.ThrowsAsync<BadRequestException>(() => replayed.ExchangeAsync(Exchange(), default));

        Assert.Equal(("jane@example.test", null), (identity.Email, identity.Name));
        Assert.Equal(OidcTokenClient.InvalidTokenCode, error.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => nameless.ExchangeAsync(null!, default));
    }

    [Theory]
    [InlineData("""{"issuer":"https://idp.test","authorization_endpoint":5}""")]
    [InlineData("""{"issuer":"https://idp.test","authorization_endpoint":""}""")]
    [InlineData("""{"issuer":""}""")]
    public async Task ADiscoveryDocumentWithUnusableValues_IsRefused(string body)
    {
        var client = new OidcDiscoveryClient(Client(_ => Json(body)));

        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => client.DiscoverAsync(Issuer, default));
    }

    [Theory]
    [InlineData("https://user@idp.test/metadata")]
    [InlineData("metadata")]
    public async Task OnlyAbsoluteHttpsAddressesWithoutCredentials_AreCalled(string url)
    {
        var client = new SamlMetadataClient(Client(_ => Json("<xml/>")));

        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => client.FetchAsync(url, default));
    }

    [Fact]
    public async Task ASlowProviderIsUnavailable_UnlessTheCallerGaveUp()
    {
        var client = new SamlMetadataClient(Client(_ => throw new TaskCanceledException("timeout")));
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAsync<UpstreamFailureException>(() => client.FetchAsync(Issuer, default));
        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.FetchAsync(Issuer, cancelled.Token));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheGuardedHandler_DoesNotReachAClosedOrForbiddenHost(bool allowPrivateNetworks)
    {
        using var handler = SsoHttpHandlerFactory.Create(new SsoHttpOptions { AllowPrivateNetworks = allowPrivateNetworks });
        using var client = new HttpClient(handler, disposeHandler: false);

        _ = await Assert.ThrowsAsync<HttpRequestException>(() => client.GetStringAsync(new Uri("http://127.0.0.1:1/")));
    }

    [Theory]
    [InlineData("192.0.0.8", false)]
    [InlineData("192.0.1.1", true)]
    [InlineData("192.169.0.1", true)]
    [InlineData("100.128.0.1", true)]
    [InlineData("fec0::1", false)]
    public void TheAddressGuard_KnowsTheEdgesOfTheReservedRanges(string address, bool expected) =>
        Assert.Equal(expected, OutboundAddressGuard.IsPublic(IPAddress.Parse(address)));

    [Fact]
    public async Task APasskeyCeremony_IsTakenOnce()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var store = new MemoryPasskeyCeremonyStore(cache);
        var ceremony = Guid.NewGuid();
        await store.SaveAsync(ceremony, "options", TimeSpan.FromMinutes(1), default);

        Assert.Equal("options", await store.TakeAsync(ceremony, default));
        Assert.Null(await store.TakeAsync(ceremony, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => store.SaveAsync(ceremony, null!, TimeSpan.FromMinutes(1), default));
    }

    private static HttpClient Client(Func<HttpRequestMessage, HttpResponseMessage> answer) => new(new RoutedHttpHandler(answer));

    private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static OidcExchangeRequest Exchange() =>
        new(Issuer, "https://idp.test/token", "https://idp.test/keys", "client", "secret", "client_secret_post", "https://app.test/cb", "code", "verifier", "nonce-1", "groups");

    private static HttpClient Provider(string token)
    {
        var parameters = Key.ExportParameters(includePrivateParameters: false);
        var keys = JsonSerializer.Serialize(new { keys = new[] { new { kty = "RSA", kid = "k1", use = "sig", alg = "RS256", n = Base64UrlEncoder.Encode(parameters.Modulus), e = Base64UrlEncoder.Encode(parameters.Exponent) } } });
        var answer = JsonSerializer.Serialize(new { id_token = token });
        return Client(request => Json(request.Method == HttpMethod.Post ? answer : keys));
    }

    private static string Token(string? nonce)
    {
        var claims = new Dictionary<string, object>(StringComparer.Ordinal) { ["email"] = "jane@example.test" };
        if (nonce is not null)
        {
            claims["nonce"] = nonce;
        }

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = "client",
            Claims = claims,
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(new RsaSecurityKey(Key) { KeyId = "k1" }, SecurityAlgorithms.RsaSha256),
        });
    }
}
