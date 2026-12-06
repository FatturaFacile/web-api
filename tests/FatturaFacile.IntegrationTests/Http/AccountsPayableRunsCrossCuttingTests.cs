// <copyright file="AccountsPayableRunsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PaymentRunsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountsPayableRunsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] ReadPaths = [string.Empty, "/{id}"];

    private static readonly string[] PostPaths =
    [
        string.Empty,
        "/preview",
        "/{id}/submit",
        "/{id}/recall",
        "/{id}/approve",
        "/{id}/reject",
        "/{id}/execute",
        "/{id}/cancel",
    ];

    private static readonly string[] DeletePaths = ["/{id}/items/{item}"];

    [Fact]
    public async Task Anonymous_IsUnauthorizedOnEveryEndpoint()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendAllAsync(client, Guid.CreateVersion7());

        Assert.Equal(ReadPaths.Length + PostPaths.Length + DeletePaths.Length, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheAccountsPayableModule_IsForbiddenOnEveryEndpoint()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunDenied", invoices: 0);
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendAllAsync(client, Guid.CreateVersion7());

        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadAndPreviewButNotWrite()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.CreateRunIdAsync();
        var item = (await owner.ReadRunAsync(id)).GetProperty("items")[0].GetProperty("open_item_id").GetString();
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Runs);
        using var show = await reader.GetAtAsync($"{Runs}/{id}");
        using var preview = await reader.PostAsJsonAsync(Runs + "/preview", Criteria());
        using var create = await reader.CreateRunAsync();
        using var submit = await reader.RunActionAsync(id, "submit");
        using var recall = await reader.RunActionAsync(id, "recall");
        using var execute = await reader.RunActionAsync(id, "execute");
        using var cancel = await reader.RunActionAsync(id, "cancel");
        using var remove = await reader.DeleteAtAsync($"{Runs}/{id}/items/{item}");

        foreach (var response in new[] { list, show, preview })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        foreach (var response in new[] { create, submit, recall, execute, cancel, remove })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task Accountant_CanPrepareARunButNotApproveOrRejectIt()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunAccountant");
        using var accountant = await factory.CreateBearerClientAsync(world.AccountantEmail);
        var id = await accountant.CreateRunIdAsync();
        using var submit = await accountant.RunActionAsync(id, "submit");

        using var approve = await accountant.RunActionAsync(id, "approve");
        using var reject = await accountant.PostAsJsonAsync($"{Runs}/{id}/reject", new { reason = "No funds" });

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

        foreach (var path in PostPaths)
        {
            using var response = await client.PostAsJsonAsync(Runs + Fill(path, id), new { });
            Assert.Equal(419, (int)response.StatusCode);
        }

        foreach (var path in DeletePaths)
        {
            using var response = await client.DeleteAtAsync(Runs + Fill(path, id));
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheRunOnlyOnce()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "run-" + Guid.NewGuid().ToString("N");
        var body = Criteria();

        using var first = await http.PostIdempotentAsync(Runs, body, key);
        using var replay = await http.PostIdempotentAsync(Runs, body, key);
        var runs = await PayablesTestSupport.ReadDataAsync(http, Runs);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, runs.GetArrayLength());
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunTenancy");
        var foreignWorld = await factory.SeedPayablesWorldAsync("ApRunForeign");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignClient = await factory.CreateBearerClientAsync(foreignWorld.OwnerEmail);
        var foreignRun = await foreignClient.CreateRunDataAsync();
        var foreignId = foreignRun.Id();
        var foreignItem = foreignRun.GetProperty("items")[0].GetProperty("open_item_id").GetString();

        using var show = await http.GetAtAsync($"{Runs}/{foreignId}");
        using var submit = await http.RunActionAsync(foreignId, "submit");
        using var recall = await http.RunActionAsync(foreignId, "recall");
        using var approve = await http.RunActionAsync(foreignId, "approve");
        using var execute = await http.RunActionAsync(foreignId, "execute");
        using var cancel = await http.RunActionAsync(foreignId, "cancel");
        using var reject = await http.PostAsJsonAsync($"{Runs}/{foreignId}/reject", new { reason = "Not mine" });
        using var remove = await http.DeleteAtAsync($"{Runs}/{foreignId}/items/{foreignItem}");
        var runs = await PayablesTestSupport.ReadDataAsync(http, Runs);
        var bySupplier = await PayablesTestSupport.ReadDataAsync(http, $"{Runs}?supplier_id={foreignWorld.Supplier}");
        using var preview = await http.PostAsJsonAsync(Runs + "/preview", new { currency = "EUR", cutoff_date = "2030-01-01", execution_date = ExecutionDate(), supplier_ids = new[] { foreignWorld.Supplier } });

        foreach (var response in new[] { show, submit, recall, approve, execute, cancel, reject, remove })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(0, runs.GetArrayLength());
        Assert.Equal(0, bySupplier.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, preview.StatusCode);
    }

    private static string Fill(string path, Guid id) =>
        path.Replace("{id}", id.ToString(), StringComparison.Ordinal).Replace("{item}", id.ToString(), StringComparison.Ordinal);

    private static async Task<List<HttpResponseMessage>> SendAllAsync(HttpClient client, Guid id)
    {
        List<HttpResponseMessage> responses = [];
        foreach (var path in ReadPaths)
        {
            responses.Add(await client.GetAtAsync(Runs + Fill(path, id)));
        }

        foreach (var path in PostPaths)
        {
            responses.Add(await client.PostAsJsonAsync(Runs + Fill(path, id), new { }));
        }

        foreach (var path in DeletePaths)
        {
            responses.Add(await client.DeleteAtAsync(Runs + Fill(path, id)));
        }

        return responses;
    }
}
