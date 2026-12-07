// <copyright file="SwissVatAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SwissVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissVatAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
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
        using var world = await factory.SeedSwissVatWorldAsync("SvxDenied");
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
        using var world = await factory.SeedSwissVatWorldAsync("SvxReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var endpoint in Endpoints())
        {
            using var response = await SendAsync(client, endpoint);
            var expected = endpoint.IsWrite ? HttpStatusCode.Forbidden : HttpStatusCode.OK;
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
        yield return new Endpoint(HttpMethod.Get, ConfigRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Put, ConfigRoot, IsWrite: true);
        yield return new Endpoint(HttpMethod.Get, SectorsRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Get, TaxCodesRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Post, TaxCodesRoot, IsWrite: true);
        yield return new Endpoint(HttpMethod.Put, $"{TaxCodesRoot}/{id}", IsWrite: true);
        yield return new Endpoint(HttpMethod.Get, AdjustmentsRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Post, AdjustmentsRoot, IsWrite: true);
        yield return new Endpoint(HttpMethod.Put, $"{AdjustmentsRoot}/{id}", IsWrite: true);
        yield return new Endpoint(HttpMethod.Delete, $"{AdjustmentsRoot}/{id}", IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, $"{AdjustmentsRoot}/{id}/approve", IsWrite: true);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, Endpoint endpoint)
    {
        using var request = new HttpRequestMessage(endpoint.Method, new Uri(endpoint.Path, UriKind.Relative));
        if (endpoint.IsWrite && endpoint.Method != HttpMethod.Delete)
        {
            request.Content = JsonContent.Create(new { });
        }

        return await client.SendAsync(request);
    }

    private sealed record Endpoint(HttpMethod Method, string Path, bool IsWrite);
}
