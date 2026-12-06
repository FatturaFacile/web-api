// <copyright file="AccountsPayableCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayablesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountsPayableCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Ap = "/api/v1/accounts-payable";

    private static readonly string[] ReadPaths =
    [
        "/aging",
        "/aging/export/pdf",
        "/aging/export/xlsx",
        "/open-items",
        "/open-items/{id}",
        "/open-items/{id}/history",
    ];

    private static readonly string[] PostPaths =
    [
        "/open-items",
        "/open-items/{id}/block",
        "/open-items/{id}/dispute",
        "/open-items/{id}/release",
    ];

    private static readonly string[] PutPaths = ["/open-items/{id}/skonto-terms"];

    [Fact]
    public async Task Anonymous_IsUnauthorizedOnEveryEndpoint()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendAllAsync(client, Guid.CreateVersion7());

        Assert.Equal(ReadPaths.Length + PostPaths.Length + PutPaths.Length, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheAccountsPayableModule_IsForbiddenOnEveryEndpoint()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiApDenied", invoices: 0);
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendAllAsync(client, Guid.CreateVersion7());

        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiApReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await ReadDataAsync(owner, Ap + "/open-items")).EnumerateArray().First().Id();
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Ap + "/open-items");
        using var show = await reader.GetAtAsync($"{Ap}/open-items/{id}");
        using var history = await reader.GetAtAsync($"{Ap}/open-items/{id}/history");
        using var aging = await reader.GetAtAsync(Ap + "/aging");
        using var create = await reader.PostAsJsonAsync(Ap + "/open-items", new { });
        using var block = await reader.PostAsJsonAsync($"{Ap}/open-items/{id}/block", new { reason = "Check" });
        using var dispute = await reader.PostAsJsonAsync($"{Ap}/open-items/{id}/dispute", new { reason = "Check" });
        using var release = await reader.PostAsJsonAsync($"{Ap}/open-items/{id}/release", new { reason = "Check" });
        using var terms = await reader.PutAsJsonAsync($"{Ap}/open-items/{id}/skonto-terms", new { skonto_percentage = (decimal?)null, skonto_days = (int?)null });

        foreach (var response in new[] { list, show, history, aging })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        foreach (var response in new[] { create, block, dispute, release, terms })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task Accountant_CanKeepTheLedger()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiApAccountant");
        using var accountant = await factory.CreateBearerClientAsync(world.AccountantEmail);
        var id = (await ReadDataAsync(accountant, Ap + "/open-items")).EnumerateArray().First().Id();

        using var block = await accountant.PostAsJsonAsync($"{Ap}/open-items/{id}/block", new { reason = "Check" });
        using var release = await accountant.PostAsJsonAsync($"{Ap}/open-items/{id}/release", new { reason = "Checked" });

        Assert.Equal(HttpStatusCode.OK, block.StatusCode);
        Assert.Equal(HttpStatusCode.OK, release.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var path in PostPaths)
        {
            using var response = await client.PostAsJsonAsync(Ap + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { });
            Assert.Equal(419, (int)response.StatusCode);
        }

        foreach (var path in PutPaths)
        {
            using var response = await client.PutAsJsonAsync(Ap + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { });
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiApTenancy");
        var foreignWorld = await factory.SeedPayablesWorldAsync("ApiApForeign");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignClient = await factory.CreateBearerClientAsync(foreignWorld.OwnerEmail);
        var foreignItem = (await ReadDataAsync(foreignClient, Ap + "/open-items")).EnumerateArray().First().Id();

        using var show = await http.GetAtAsync($"{Ap}/open-items/{foreignItem}");
        using var history = await http.GetAtAsync($"{Ap}/open-items/{foreignItem}/history");
        using var block = await http.PostAsJsonAsync($"{Ap}/open-items/{foreignItem}/block", new { reason = "Check" });
        using var dispute = await http.PostAsJsonAsync($"{Ap}/open-items/{foreignItem}/dispute", new { reason = "Check" });
        using var release = await http.PostAsJsonAsync($"{Ap}/open-items/{foreignItem}/release", new { reason = "Check" });
        using var terms = await http.PutAsJsonAsync($"{Ap}/open-items/{foreignItem}/skonto-terms", new { skonto_percentage = (decimal?)null, skonto_days = (int?)null });
        var bySupplier = await ReadDataAsync(http, $"{Ap}/open-items?supplier_id={foreignWorld.Supplier}");
        var aging = await ReadDataAsync(http, $"{Ap}/aging?currency=EUR&supplier_id={foreignWorld.Supplier}");
        var own = await ReadDataAsync(http, Ap + "/open-items");

        foreach (var response in new[] { show, history, block, dispute, release, terms })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(0, bySupplier.GetArrayLength());
        Assert.Equal(0, aging.GetProperty("suppliers").GetArrayLength());
        Assert.Equal(2, own.GetArrayLength());
    }

    private static async Task<List<HttpResponseMessage>> SendAllAsync(HttpClient client, Guid id)
    {
        List<HttpResponseMessage> responses = [];
        foreach (var path in ReadPaths)
        {
            responses.Add(await client.GetAtAsync(Ap + path.Replace("{id}", id.ToString(), StringComparison.Ordinal)));
        }

        foreach (var path in PostPaths)
        {
            responses.Add(await client.PostAsJsonAsync(Ap + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { }));
        }

        foreach (var path in PutPaths)
        {
            responses.Add(await client.PutAsJsonAsync(Ap + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { }));
        }

        return responses;
    }
}
