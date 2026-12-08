// <copyright file="ItalianVatAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        foreach (var endpoint in Endpoints())
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task AUserDeniedTheModule_IsForbiddenEverywhere()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvxDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        foreach (var endpoint in Endpoints())
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task AReadOnlyUser_ReadsButCannotWrite()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvxReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var endpoint in Endpoints())
        {
            using var response = await SendAsync(client, endpoint);
            var expected = endpoint.IsWrite ? HttpStatusCode.Forbidden : endpoint.ReadStatus;
            Assert.True(response.StatusCode == expected, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        foreach (var endpoint in Endpoints().Where(e => e.IsWrite))
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True((int)response.StatusCode == 419, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    private static IEnumerable<Endpoint> Endpoints()
    {
        var id = Guid.CreateVersion7();
        yield return new Endpoint(HttpMethod.Get, SectionsRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Post, SectionsRoot, IsWrite: true);
        yield return new Endpoint(HttpMethod.Put, $"{SectionsRoot}/{id}", IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, EntriesRoot, IsWrite: true);
        yield return new Endpoint(HttpMethod.Delete, $"{EntriesRoot}/{id}", IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, $"{EntriesRoot}/{id}/reverse", IsWrite: true);
        yield return new Endpoint(HttpMethod.Get, $"{RegistersRoot}/{id}?from=2025-01-01&to=2025-12-31", IsWrite: false, HttpStatusCode.NotFound);
        yield return new Endpoint(HttpMethod.Post, $"{RegistersRoot}/{id}/prints", IsWrite: true);
        yield return new Endpoint(HttpMethod.Get, PrintsRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Get, $"{PrintsRoot}/{id}/pdf", IsWrite: false, HttpStatusCode.NotFound);
        yield return new Endpoint(HttpMethod.Get, $"{PrintsRoot}/{id}/verify", IsWrite: false, HttpStatusCode.NotFound);
        yield return new Endpoint(HttpMethod.Post, BridgeRoute, IsWrite: true);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, Endpoint endpoint)
    {
        using var request = new HttpRequestMessage(endpoint.Method, new Uri(endpoint.Path, UriKind.Relative));
        if (endpoint.IsWrite)
        {
            request.Content = JsonContent.Create(new { });
        }

        return await client.SendAsync(request);
    }

    private sealed record Endpoint(HttpMethod Method, string Path, bool IsWrite, HttpStatusCode ReadStatus = HttpStatusCode.OK);
}
