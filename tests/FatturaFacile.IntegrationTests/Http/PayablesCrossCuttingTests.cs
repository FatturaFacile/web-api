// <copyright file="PayablesCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayablesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PayablesCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] ReadPaths =
    [
        "/aging",
        "/aging/export/xlsx",
        "/aging/export/pdf",
        "/batches",
        "/batches/{id}",
        "/items",
        "/items/summary",
        "/items/{id}",
    ];

    private static readonly string[] WritePaths =
    [
        "/batches",
        "/batches/preview",
        "/batches/{id}/submit",
        "/batches/{id}/approve",
        "/batches/{id}/reject",
        "/batches/{id}/execute",
        "/batches/{id}/cancel",
        "/items/{id}/block",
        "/items/{id}/release",
    ];

    [Fact]
    public async Task Anonymous_IsUnauthorizedOnEveryEndpoint()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendAllAsync(client, Guid.CreateVersion7(), includePreview: true);

        Assert.Equal(ReadPaths.Length + WritePaths.Length, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheAccountsPayableModule_IsForbiddenOnEveryEndpoint()
    {
        var world = await factory.SeedPayablesWorldAsync("ApDenied", invoices: 0);
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendAllAsync(client, Guid.CreateVersion7(), includePreview: true);

        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedPayablesWorldAsync("ApReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.FirstPayableIdAsync();
        var batch = await owner.CreateBatchIdAsync();
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Root + "/items");
        using var show = await reader.GetAtAsync($"{Root}/items/{id}");
        using var summary = await reader.GetAtAsync(Root + "/items/summary");
        using var aging = await reader.GetAtAsync(Root + "/aging");
        using var batches = await reader.GetAtAsync(Root + "/batches");
        using var shown = await reader.GetAtAsync($"{Root}/batches/{batch}");
        using var block = await reader.PostAsJsonAsync($"{Root}/items/{id}/block", new { kind = "block", reason = "Check" });
        using var release = await reader.PostAsJsonAsync($"{Root}/items/{id}/release", new { reason = "Check" });
        using var create = await reader.CreateBatchAsync([id]);
        using var submit = await reader.PostEmptyAsync($"{Root}/batches/{batch}/submit");
        using var cancel = await reader.PostEmptyAsync($"{Root}/batches/{batch}/cancel");

        foreach (var response in new[] { list, show, summary, aging, batches, shown })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        foreach (var response in new[] { block, release, create, submit, cancel })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task Accountant_CanPrepareARunButNotApproveOrRejectIt()
    {
        var world = await factory.SeedPayablesWorldAsync("ApAccountant");
        using var accountant = await factory.CreateBearerClientAsync(world.AccountantEmail);
        var batch = await accountant.CreateBatchIdAsync();
        using var submit = await accountant.PostEmptyAsync($"{Root}/batches/{batch}/submit");

        using var approve = await accountant.PostEmptyAsync($"{Root}/batches/{batch}/approve");
        using var reject = await accountant.PostAsJsonAsync($"{Root}/batches/{batch}/reject", new { reason = "No funds" });

        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, approve.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reject.StatusCode);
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
    public async Task CreateBatch_WithAnIdempotencyKey_CreatesTheRunOnlyOnce()
    {
        var world = await factory.SeedPayablesWorldAsync("ApIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ids = (await http.ListPayablesAsync()).EnumerateArray().Select(row => row.Id()).ToArray();
        var key = "ap-" + Guid.NewGuid().ToString("N");
        var body = new { cutoff_date = "2030-01-01", prioritize_skonto = false, currency = "EUR", item_ids = ids, set_off_ids = Array.Empty<string>() };

        using var first = await http.PostIdempotentAsync(Root + "/batches", body, key);
        using var replay = await http.PostIdempotentAsync(Root + "/batches", body, key);
        var batches = await ReadDataAsync(http, Root + "/batches");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, batches.GetArrayLength());
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedPayablesWorldAsync("ApTenancy");
        var foreignWorld = await factory.SeedPayablesWorldAsync("ApForeign");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignClient = await factory.CreateBearerClientAsync(foreignWorld.OwnerEmail);
        var foreignItem = await foreignClient.FirstPayableIdAsync();
        var foreignBatch = await foreignClient.CreateBatchIdAsync();

        using var item = await http.GetAtAsync($"{Root}/items/{foreignItem}");
        using var block = await http.PostAsJsonAsync($"{Root}/items/{foreignItem}/block", new { kind = "block", reason = "Check" });
        using var batch = await http.GetAtAsync($"{Root}/batches/{foreignBatch}");
        using var submit = await http.PostEmptyAsync($"{Root}/batches/{foreignBatch}/submit");
        using var create = await http.CreateBatchAsync([foreignItem]);
        using var bySupplier = await http.GetAtAsync($"{Root}/items?supplier_id={foreignWorld.Supplier}");
        using var previewSupplier = await http.PostAsJsonAsync(Root + "/batches/preview", new { cutoff_date = "2030-01-01", prioritize_skonto = false, currency = "EUR", supplier_id = foreignWorld.Supplier });
        var own = await http.ListPayablesAsync();
        var batches = await ReadDataAsync(http, Root + "/batches");

        Assert.Equal(HttpStatusCode.NotFound, item.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, block.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, batch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, submit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, create.StatusCode);
        Assert.Equal(HttpStatusCode.OK, bySupplier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, previewSupplier.StatusCode);
        Assert.Equal(2, own.GetArrayLength());
        Assert.Equal(0, batches.GetArrayLength());
    }

    private static async Task<List<HttpResponseMessage>> SendAllAsync(HttpClient client, Guid id, bool includePreview)
    {
        List<HttpResponseMessage> responses = [];
        foreach (var path in ReadPaths)
        {
            responses.Add(await client.GetAtAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal)));
        }

        foreach (var path in WritePaths)
        {
            if (!includePreview && path.EndsWith("preview", StringComparison.Ordinal))
            {
                continue;
            }

            responses.Add(await client.PostAsJsonAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { }));
        }

        return responses;
    }
}
