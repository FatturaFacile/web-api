// <copyright file="ReceivablesItemsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesItemsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesItemsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] ReadPaths =
    [
        "/items",
        "/items/{id}",
        "/customers/{id}/ledger",
        "/customers/{id}/unreconciled-payments",
        "/customers/{id}/statement",
        "/customers/{id}/statement/pdf",
        "/customers/{id}/statement/xlsx",
    ];

    private static readonly string[] WritePaths =
    [
        "/items/{id}/dispute",
        "/allocations",
        "/allocations/{id}/reverse",
        "/customers/{id}/statement/send",
    ];

    [Fact]
    public async Task Anonymous_IsUnauthorizedOnEveryEndpoint()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendAllAsync(client, Guid.CreateVersion7());

        Assert.Equal(ReadPaths.Length + WritePaths.Length + 2, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbiddenOnEveryEndpoint()
    {
        var world = await factory.SeedCatalogWorldAsync("RxDenied");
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
        var (owner, world, customer) = await factory.SeedReceivablesAsync("RxReader");
        using var ownerClient = owner;
        var id = await ownerClient.FirstItemIdAsync();
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Root + "/items");
        using var show = await reader.GetAtAsync($"{Root}/items/{id}");
        using var ledger = await reader.GetAtAsync($"{LedgerRoot}/{customer}/aging");
        using var dispute = await reader.PostAsJsonAsync($"{Root}/items/{id}/dispute", new { disputed = true, reason = "x" });
        using var allocate = await reader.AllocateAsync(id, 1m);
        using var reverse = await reader.PostAsJsonAsync($"{Root}/allocations/{Guid.NewGuid()}/reverse", new { });
        using var send = await reader.PostAsJsonAsync($"{Root}/customers/{customer}/statement/send", new { from = "2026-01-01", to = "2026-02-01", recipient = "a@b.test" });

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ledger.StatusCode);
        foreach (var response in new[] { dispute, allocate, reverse, send })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Equal(122m, (await ownerClient.ListItemsAsync()).EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var path in WritePaths)
        {
            using var response = await client.PostAsJsonAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { });
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    [Fact]
    public async Task Allocate_WithAnIdempotencyKey_RecordsTheAllocationOnlyOnce()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RxIdem");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        var key = "ri-" + Guid.NewGuid().ToString("N");
        var body = new { allocations = new[] { new { receivable_item_id = id, type = "payment", amount = 10m, value_date = "2026-06-01" } } };

        using var first = await http.PostIdempotentAsync(Root + "/allocations", body, key);
        using var replay = await http.PostIdempotentAsync(Root + "/allocations", body, key);
        var items = await http.ListItemsAsync();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(112m, items.EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }

    [Fact]
    public async Task Items_OfAnotherTenant_AreInvisible()
    {
        var (client, world, _) = await factory.SeedReceivablesAsync("RxTenancy");
        using var http = client;
        var foreign = await factory.AddContactAsync(world.Foreign, "Other");
        _ = await factory.SeedDraftInvoiceAsync(world.Foreign, foreign, approved: true);

        using var byCustomer = await http.GetAtAsync($"{Root}/items?customer_id={foreign}");
        using var ledger = await http.GetAtAsync($"{Root}/customers/{foreign}/ledger");
        using var statement = await http.GetAtAsync($"{Root}/customers/{foreign}/statement");
        using var send = await http.PostAsJsonAsync($"{Root}/customers/{foreign}/statement/send", new { from = "2026-01-01", to = "2026-02-01", recipient = "a@b.test" });
        using var unreconciled = await http.GetAtAsync($"{Root}/customers/{foreign}/unreconciled-payments");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, byCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, ledger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, statement.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, send.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unreconciled.StatusCode);
    }

    private static async Task<List<HttpResponseMessage>> SendAllAsync(HttpClient client, Guid id)
    {
        List<HttpResponseMessage> responses = [];
        foreach (var path in ReadPaths)
        {
            responses.Add(await client.GetAtAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal)));
        }

        foreach (var path in WritePaths)
        {
            responses.Add(await client.PostAsJsonAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { }));
        }

        responses.Add(await client.GetAtAsync($"{LedgerRoot}/{id}/statement"));
        responses.Add(await client.GetAtAsync($"{LedgerRoot}/{id}/aging"));
        return responses;
    }
}
