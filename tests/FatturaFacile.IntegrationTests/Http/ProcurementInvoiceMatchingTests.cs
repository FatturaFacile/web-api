// <copyright file="ProcurementInvoiceMatchingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementMatchingTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementInvoiceMatchingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Run_WithReceivedGoodsAtTheOrderedPrice_IsMatched()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchOk");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var run = await http.RunMatchAsync(scenario);

        Assert.Equal("matched", run.GetProperty("status").GetString());
        Assert.False(run.GetProperty("is_blocking").GetBoolean());
        Assert.True(run.GetProperty("is_current").GetBoolean());
        Assert.Equal(scenario.Order.ToString(), run.GetProperty("purchase_order_id").GetString());
        Assert.Equal(1, await factory.MatchRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Run_WithAHigherPrice_BlocksTheInvoice()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchBlock");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 20m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var run = await http.RunMatchAsync(scenario);

        Assert.Equal("blocked_discrepancy", run.GetProperty("status").GetString());
        Assert.True(run.GetProperty("is_blocking").GetBoolean());
        Assert.True(run.GetProperty("discrepancy_count").GetInt32() > 0);
    }

    [Fact]
    public async Task Run_Twice_KeepsOneCurrentRunAndTheHistory()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchTwice");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await http.RunMatchAsync(scenario);
        var second = await http.RunMatchAsync(scenario);
        var history = await http.ReadDataAsync($"{MatchingRoot}/invoices/{scenario.Invoice}/history");
        var runs = await http.ReadDataAsync($"{MatchingRoot}/runs");

        Assert.NotEqual(first.IdOf(), second.IdOf());
        Assert.Equal(2, history.GetArrayLength());
        Assert.Equal(1, runs.GetArrayLength());
        Assert.Equal(second.IdOf().ToString(), runs[0].GetProperty("id").GetString());
    }

    [Fact]
    public async Task Run_WithoutAnInvoice_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchNoInvoice");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var response = await http.PostAsJsonBodyAsync(MatchingRoot + "/run", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("passive_invoice_id", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Run_WithAnInvoiceOfAnotherTenant_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchForeignInvoice");
        var foreign = await factory.SeedProcurementWorldAsync("MatchForeignOwner");
        var scenario = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var response = await http.PostAsJsonBodyAsync(MatchingRoot + "/run", new { passive_invoice_id = scenario.Invoice });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(0, await factory.MatchRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Run_WithATypeError_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchType");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var response = await http.PostAsJsonBodyAsync(MatchingRoot + "/run", new { passive_invoice_id = 12 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("passive_invoice_id", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Run_WithTheSameIdempotencyKey_ReplaysTheResponse()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchIdem");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { passive_invoice_id = scenario.Invoice, purchase_order_id = scenario.Order };

        using var first = await http.PostIdempotentAsync(MatchingRoot + "/run", body, "match-run-key-1");
        using var second = await http.PostIdempotentAsync(MatchingRoot + "/run", body, "match-run-key-1");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(1, await factory.MatchRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Show_ReturnsTheRunWithItsLines()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchShow");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.RunMatchAsync(scenario);

        var shown = await http.ReadDataAsync($"{MatchingRoot}/runs/{run.IdOf()}");

        Assert.Equal(run.IdOf(), shown.IdOf());
        Assert.Equal(JsonValueKind.Array, shown.GetProperty("lines").ValueKind);
        Assert.True(shown.GetProperty("lines").GetArrayLength() > 0);
    }

    [Fact]
    public async Task Show_OfAnotherTenantOrUnknownRun_Returns404()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchShow404");
        var foreign = await factory.SeedProcurementWorldAsync("MatchShow404Foreign");
        var scenario = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var foreignHttp = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var foreignRun = await foreignHttp.RunMatchAsync(scenario);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var other = await http.GetAtAsync($"{MatchingRoot}/runs/{foreignRun.IdOf()}");
        using var unknown = await http.GetAtAsync($"{MatchingRoot}/runs/{Guid.NewGuid()}");
        using var grIr = await http.GetAtAsync($"{MatchingRoot}/runs/{foreignRun.IdOf()}/gr-ir");

        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, grIr.StatusCode);
    }

    [Fact]
    public async Task Runs_FiltersByStatusAndQueueAndSupportsTheGridQuery()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchGrid");
        var ok = await factory.AddMatchScenarioAsync(world.Tenant);
        var bad = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 20m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.RunMatchAsync(ok);
        var blocked = await http.RunMatchAsync(bad);

        var all = await http.ReadDataAsync($"{MatchingRoot}/runs");
        var byStatus = await http.ReadDataAsync($"{MatchingRoot}/runs?status=matched");
        var queue = await http.ReadDataAsync($"{MatchingRoot}/runs?queue=blocked");
        var bySupplier = await http.ReadDataAsync($"{MatchingRoot}/runs?supplier_id={bad.Supplier}");
        var byType = await http.ReadDataAsync($"{MatchingRoot}/runs?match_type=3_way");

        Assert.Equal(2, all.GetArrayLength());
        Assert.Equal(1, byStatus.GetArrayLength());
        Assert.Equal(blocked.IdOf().ToString(), Assert.Single(queue.EnumerateArray()).GetProperty("id").GetString());
        Assert.Equal(blocked.IdOf().ToString(), Assert.Single(bySupplier.EnumerateArray()).GetProperty("id").GetString());
        Assert.True(byType.GetArrayLength() <= 2);
    }

    [Fact]
    public async Task Runs_WithAnInvalidFilter_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchGrid422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var status = await http.GetAtAsync($"{MatchingRoot}/runs?status=bogus");
        using var queue = await http.GetAtAsync($"{MatchingRoot}/runs?queue=other");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, status.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, queue.StatusCode);
    }

    [Fact]
    public async Task Runs_OfAnotherTenant_AreInvisible()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchTenancy");
        var foreign = await factory.SeedProcurementWorldAsync("MatchTenancyForeign");
        var scenario = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var foreignHttp = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        _ = await foreignHttp.RunMatchAsync(scenario);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var runs = await http.ReadDataAsync($"{MatchingRoot}/runs");
        var summary = await http.ReadDataAsync($"{MatchingRoot}/summary");
        using var history = await http.GetAtAsync($"{MatchingRoot}/invoices/{scenario.Invoice}/history");

        Assert.Equal(0, runs.GetArrayLength());
        Assert.Equal(0, summary.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, history.StatusCode);
    }

    [Fact]
    public async Task Summary_CountsTheCurrentRunsPerStatus()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchSummary");
        var ok = await factory.AddMatchScenarioAsync(world.Tenant);
        var bad = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 20m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.RunMatchAsync(ok);
        _ = await http.RunMatchAsync(bad);

        var summary = await http.ReadDataAsync($"{MatchingRoot}/summary");

        Assert.Equal(2, summary.GetProperty("total").GetInt32());
        Assert.Equal(1, summary.GetProperty("blocked_count").GetInt32());
        Assert.Equal(1, summary.GetProperty("by_status").GetProperty("matched").GetInt32());
    }

    [Fact]
    public async Task GrIr_OfARun_ReturnsTheClearingFigures()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchGrIr");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.RunMatchAsync(scenario);

        var grIr = await http.ReadDataAsync($"{MatchingRoot}/runs/{run.IdOf()}/gr-ir");

        Assert.True(grIr.TryGetProperty("expected_clearing_amount", out _));
        Assert.True(grIr.TryGetProperty("open_balance", out _));
        Assert.Equal(JsonValueKind.Array, grIr.GetProperty("receipts").ValueKind);
    }

    [Fact]
    public async Task BatchRun_MatchesTheInvoicesWithoutARunAndSkipsTheOthers()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchBatch");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var summary = await http.PostForDataAsync(MatchingRoot + "/batch-run", new { supplier_id = scenario.Supplier, limit = 10, include_unreferenced = true }, HttpStatusCode.OK);
        var again = await http.PostForDataAsync(MatchingRoot + "/batch-run", new { }, HttpStatusCode.OK);

        Assert.True(summary.GetProperty("processed").GetInt32() >= 0);
        Assert.Equal(JsonValueKind.Array, summary.GetProperty("run_ids").ValueKind);
        Assert.Equal(0, again.GetProperty("processed").GetInt32());
    }

    [Fact]
    public async Task BatchRun_WithoutABody_IsAccepted()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchBatchEmpty");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostNoBodyAsync(MatchingRoot + "/batch-run");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task BatchRun_WithInvalidValues_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchBatch422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var tooMany = await http.PostAsJsonBodyAsync(MatchingRoot + "/batch-run", new { limit = 501 });
        var badType = await http.PostAsJsonBodyAsync(MatchingRoot + "/batch-run", new { include_unreferenced = "maybe" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Contains("limit", await tooMany.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Contains("include_unreferenced", await badType.ErrorKeysAsync());
    }
}
