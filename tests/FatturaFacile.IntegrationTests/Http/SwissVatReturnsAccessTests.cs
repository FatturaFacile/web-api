// <copyright file="SwissVatReturnsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SwissVatReturnTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissVatReturnsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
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
        using var world = await factory.SeedSwissVatWorldAsync("SvrxDenied");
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
        using var world = await factory.SeedSwissVatWorldAsync("SvrxReader");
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
        yield return new Endpoint(HttpMethod.Get, BezugsteuerRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Post, BezugsteuerRoot, IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, BezugsteuerRoot + "/detect", IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, $"{BezugsteuerRoot}/{id}/confirm", IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, $"{BezugsteuerRoot}/{id}/exclude", IsWrite: true);
        yield return new Endpoint(HttpMethod.Get, ReturnsRoot, IsWrite: false);
        yield return new Endpoint(HttpMethod.Post, ReturnsRoot + "/calculate", IsWrite: true);
        yield return new Endpoint(HttpMethod.Get, $"{ReturnsRoot}/{id}", IsWrite: false, HttpStatusCode.NotFound);
        yield return new Endpoint(HttpMethod.Get, $"{ReturnsRoot}/{id}/flow", IsWrite: false, HttpStatusCode.NotFound);
        yield return new Endpoint(HttpMethod.Get, $"{ReturnsRoot}/{id}/reconciliation", IsWrite: false, HttpStatusCode.NotFound);
        yield return new Endpoint(HttpMethod.Get, $"{ReturnsRoot}/{id}/exports", IsWrite: false, HttpStatusCode.NotFound);
        yield return new Endpoint(HttpMethod.Post, $"{ReturnsRoot}/{id}/validate", IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, $"{ReturnsRoot}/{id}/finalize", IsWrite: true);
        yield return new Endpoint(HttpMethod.Post, $"{ReturnsRoot}/{id}/export-xml", IsWrite: true);
        yield return new Endpoint(HttpMethod.Get, $"{ExportsRoot}/{id}/download", IsWrite: false, HttpStatusCode.NotFound);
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
