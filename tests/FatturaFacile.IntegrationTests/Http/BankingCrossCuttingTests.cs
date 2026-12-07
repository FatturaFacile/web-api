// <copyright file="BankingCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankingCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Statements = BankingTestSupport.StatementsRoot;
    private const string Reconciliation = BankingTestSupport.ReconciliationRoot;
    private const string Rules = BankingTestSupport.RulesRoot;
    private const string Iso = BankingTestSupport.Iso20022Root;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var ids = new Ids(Guid.CreateVersion7().ToString(), Guid.CreateVersion7().ToString(), Guid.CreateVersion7().ToString());

        foreach (var endpoint in Reads(ids).Concat(Writes(ids)))
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task UserWithoutTheTreasuryModule_IsForbiddenOnEveryEndpoint()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        var ids = new Ids(Guid.CreateVersion7().ToString(), Guid.CreateVersion7().ToString(), Guid.CreateVersion7().ToString());

        foreach (var endpoint in Reads(ids).Concat(Writes(ids)))
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankReader");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ids = await SeedAsync(owner, "reader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var endpoint in Reads(ids))
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.OK, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }

        foreach (var endpoint in Writes(ids))
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task RowsOfAnotherTenant_AreNotFound()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankTenant");
        var other = await factory.SeedPurchasesWorldAsync("BankTenantOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var invoice = await owner.CreateInvoiceAsync(contact);
        var ids = await SeedAsync(owner, "tenant");
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var notFound = new[]
        {
            new Endpoint(HttpMethod.Get, $"{Statements}/{ids.Statement}"),
            new Endpoint(HttpMethod.Post, $"{Statements}/{ids.Statement}/reconcile"),
            new Endpoint(HttpMethod.Post, $"{Statements}/lines/{ids.Line}/categorize", new { category = "tax" }),
            new Endpoint(HttpMethod.Post, $"{Statements}/lines/{ids.Line}/manual-match", new { invoice_id = invoice.Id() }),
            new Endpoint(HttpMethod.Post, $"{Statements}/lines/{ids.Line}/unmatch"),
            new Endpoint(HttpMethod.Post, $"{Reconciliation}/transactions/{ids.Line}/match", new { invoice_id = invoice.Id() }),
            new Endpoint(HttpMethod.Put, $"{Rules}/{ids.Rule}", new { priority = 9 }),
            new Endpoint(HttpMethod.Delete, $"{Rules}/{ids.Rule}"),
        };

        foreach (var endpoint in notFound)
        {
            using var response = await SendAsync(intruder, endpoint);
            Assert.True(response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }

        using var statements = await intruder.GetAtAsync(Statements);
        using var transactions = await intruder.GetAtAsync(Reconciliation + "/transactions?status=all");
        using var exceptions = await intruder.GetAtAsync(Reconciliation + "/exceptions");
        using var rules = await intruder.GetAtAsync(Rules);
        using var show = await intruder.GetAtAsync($"{Statements}/{ids.Statement}");
        using var update = await intruder.PutAtAsync($"{Rules}/{ids.Rule}", new { priority = 9 });
        using var destroy = await intruder.DeleteAtAsync($"{Rules}/{ids.Rule}");
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, destroy.StatusCode);
        foreach (var list in new[] { statements, transactions, exceptions, rules })
        {
            Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        }

        using var untouched = await owner.GetAtAsync($"{Statements}/{ids.Statement}");
        Assert.Equal("draft", (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var ids = new Ids(Guid.CreateVersion7().ToString(), Guid.CreateVersion7().ToString(), Guid.CreateVersion7().ToString());

        foreach (var endpoint in Writes(ids))
        {
            using var response = await SendAsync(client, endpoint);
            Assert.True((int)response.StatusCode == 419, $"{endpoint.Method} {endpoint.Path}: {response.StatusCode}");
        }
    }

    [Fact]
    public async Task Import_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankIdemImport");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "bank-" + Guid.NewGuid().ToString("N");
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "x"));

        using var first = await client.UploadStatementAsync(Statements + "/import", xml, idempotencyKey: key);
        using var replay = await client.UploadStatementAsync(Statements + "/import", xml, idempotencyKey: key);
        using var list = await client.GetAtAsync(Statements);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task JsonWrites_WithAnIdempotencyKey_ReplayTheStoredResponse()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankIdemJson");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "rule-" + Guid.NewGuid().ToString("N");

        using var first = await PostWithKeyAsync(client, Rules, new { name = "Fees", category = "tax" }, key);
        using var replay = await PostWithKeyAsync(client, Rules, new { name = "Fees", category = "tax" }, key);
        using var list = await client.GetAtAsync(Rules);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Categorize_WithAnIdempotencyKey_ReplaysInsteadOfFailingOnTheReconciledLine()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankIdemCategorize");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Debit(5m, "fee")));
        var path = $"{Statements}/lines/{statement.StatementLineId()}/categorize";
        var key = "cat-" + Guid.NewGuid().ToString("N");

        using var first = await PostWithKeyAsync(client, path, new { category = "tax" }, key);
        using var replay = await PostWithKeyAsync(client, path, new { category = "tax" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    private static async Task<Ids> SeedAsync(HttpClient owner, string label)
    {
        var statement = await owner.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "seed " + label)));
        using var rule = await owner.PostAtAsync(Rules, new { name = "Rule " + label, category = "tax" });
        var ruleId = (await rule.ReadJsonAsync()).GetProperty("data").Id();
        return new Ids(statement.Id(), statement.StatementLineId(), ruleId);
    }

    private static Task<HttpResponseMessage> PostWithKeyAsync(HttpClient client, string path, object body, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, Endpoint endpoint)
    {
        var request = new HttpRequestMessage(endpoint.Method, endpoint.Path);
        if (endpoint.Upload)
        {
            request.Content = new MultipartFormDataContent { { new ByteArrayContent("<a/>"u8.ToArray()), "file", "statement.xml" } };
        }
        else if (endpoint.Body is not null)
        {
            request.Content = JsonContent.Create(endpoint.Body);
        }

        return client.SendAsync(request);
    }

    private static Endpoint[] Reads(Ids ids) =>
    [
        new(HttpMethod.Get, Statements),
        new(HttpMethod.Get, $"{Statements}/{ids.Statement}"),
        new(HttpMethod.Get, Reconciliation + "/transactions"),
        new(HttpMethod.Get, Reconciliation + "/exceptions"),
        new(HttpMethod.Get, Rules),
    ];

    private static Endpoint[] Writes(Ids ids) =>
    [
        new(HttpMethod.Post, Statements + "/import", Upload: true),
        new(HttpMethod.Post, $"{Statements}/{ids.Statement}/reconcile"),
        new(HttpMethod.Post, $"{Statements}/lines/{ids.Line}/categorize", new { category = "tax" }),
        new(HttpMethod.Post, $"{Statements}/lines/{ids.Line}/manual-match", new { invoice_id = Guid.CreateVersion7() }),
        new(HttpMethod.Post, $"{Statements}/lines/{ids.Line}/unmatch"),
        new(HttpMethod.Post, $"{Reconciliation}/transactions/{ids.Line}/match", new { invoice_id = Guid.CreateVersion7() }),
        new(HttpMethod.Post, Rules, new { name = "New", category = "tax" }),
        new(HttpMethod.Put, $"{Rules}/{ids.Rule}", new { priority = 3 }),
        new(HttpMethod.Delete, $"{Rules}/{ids.Rule}"),
        new(HttpMethod.Post, Iso + "/import", Upload: true),
        new(HttpMethod.Post, Iso + "/upload", Upload: true),
        new(HttpMethod.Post, Iso + "/pain001/export", new { invoice_ids = new[] { Guid.CreateVersion7() } }),
    ];

    private sealed record Ids(string Statement, string Line, string Rule);

    private sealed record Endpoint(HttpMethod Method, string Path, object? Body = null, bool Upload = false);
}
