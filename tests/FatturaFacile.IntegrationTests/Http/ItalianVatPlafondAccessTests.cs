// <copyright file="ItalianVatPlafondAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatPlafondTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatPlafondAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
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
        using var world = await factory.SeedItalianVatWorldAsync("IvaDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        foreach (var endpoint in Endpoints())
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task AReadOnlyUser_ReadsButCannotPost()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvaReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var endpoint in Endpoints())
        {
            using var response = await SendAsync(client, endpoint);
            var expected = endpoint.Method == HttpMethod.Get ? HttpStatusCode.OK : HttpStatusCode.Forbidden;
            Assert.True(response.StatusCode == expected, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task AMemberWithReadAccess_RunsTheSimulationsOnly()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvaMember");
        var email = $"iva-member-{Guid.NewGuid():N}@api.test";
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Member, "italian_vat.read");
            return user.Id;
        });
        using var client = await factory.CreateBearerClientAsync(email);

        foreach (var endpoint in Endpoints())
        {
            using var response = await SendAsync(client, endpoint);
            var expected = endpoint switch
            {
                { IsSimulation: true } => HttpStatusCode.UnprocessableEntity,
                _ when endpoint.Method == HttpMethod.Get => HttpStatusCode.OK,
                _ => HttpStatusCode.Forbidden,
            };
            Assert.True(response.StatusCode == expected, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryPost()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        foreach (var endpoint in Endpoints().Where(e => e.Method == HttpMethod.Post))
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True((int)response.StatusCode == 419, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    private static IEnumerable<Endpoint> Endpoints()
    {
        yield return new Endpoint(HttpMethod.Post, $"{PlafondRoot}/check", IsSimulation: true);
        yield return new Endpoint(HttpMethod.Post, $"{PlafondRoot}/declarations/{Guid.CreateVersion7()}/revoke");
        yield return new Endpoint(HttpMethod.Get, $"{PlafondRoot}/exporter");
        yield return new Endpoint(HttpMethod.Post, $"{PlafondRoot}/exporter/evaluate");
        yield return new Endpoint(HttpMethod.Get, $"{PlafondRoot}/monitor?year=2026");
        yield return new Endpoint(HttpMethod.Post, $"{ReceiptsRoot}/by-rate");
        yield return new Endpoint(HttpMethod.Post, $"{ReceiptsRoot}/ventilation");
        yield return new Endpoint(HttpMethod.Post, $"{ReceiptsRoot}/ventilation/preview", IsSimulation: true);
        yield return new Endpoint(HttpMethod.Get, MovementsRoot);
        yield return new Endpoint(HttpMethod.Post, MovementsRoot);
        yield return new Endpoint(HttpMethod.Get, BalancesRoot);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, Endpoint endpoint)
    {
        using var request = new HttpRequestMessage(endpoint.Method, new Uri(endpoint.Path, UriKind.Relative));
        if (endpoint.Method == HttpMethod.Post)
        {
            request.Content = JsonContent.Create(new { });
        }

        return await client.SendAsync(request);
    }

    private sealed record Endpoint(HttpMethod Method, string Path, bool IsSimulation = false);
}
