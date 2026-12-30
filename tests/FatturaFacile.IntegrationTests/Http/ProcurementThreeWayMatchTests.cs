// <copyright file="ProcurementThreeWayMatchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementMatchingTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementThreeWayMatchTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Execute_WithTheOrderedAmount_IsMatched()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeOk");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var match = await http.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(scenario, 100m), HttpStatusCode.Created);

        Assert.Equal("matched", match.GetProperty("match_status").GetString());
        Assert.Equal("0.00", match.GetProperty("variance_amount").GetString());
        Assert.Equal(scenario.Receipt.ToString(), match.GetProperty("purchase_receipt_id").GetString());
        Assert.Equal(1, await factory.ThreeWayCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Execute_WithAHigherInvoice_ReportsTheVariance()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeVariance");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 13m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var match = await http.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(scenario, 130m), HttpStatusCode.Created);

        Assert.NotEqual("matched", match.GetProperty("match_status").GetString());
        Assert.Equal("30.00", match.GetProperty("variance_amount").GetString());
    }

    [Fact]
    public async Task Execute_WithInvalidReferences_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeExecute422");
        var foreign = await factory.SeedProcurementWorldAsync("ThreeExecute422Foreign");
        var own = await factory.AddMatchScenarioAsync(world.Tenant);
        var other = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var empty = await http.PostAsJsonBodyAsync(ThreeWayRoot + "/execute", new { });
        var zero = await http.PostAsJsonBodyAsync(ThreeWayRoot + "/execute", ExecuteBody(own, 0m));
        var foreignReceipt = await http.PostAsJsonBodyAsync(ThreeWayRoot + "/execute", ExecuteBody(own with { Receipt = other.Receipt }, 100m));
        var foreignInvoice = await http.PostAsJsonBodyAsync(ThreeWayRoot + "/execute", ExecuteBody(own with { Invoice = other.Invoice }, 100m));
        var badType = await http.PostAsJsonBodyAsync(ThreeWayRoot + "/execute", new { purchase_order_id = "x", invoice_total_amount = "y" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["invoice_total_amount", "passive_invoice_id", "purchase_order_id", "purchase_receipt_id"], await empty.ErrorKeysAsync());
        Assert.Contains("invoice_total_amount", await zero.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignReceipt.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignInvoice.StatusCode);
        Assert.Contains("purchase_order_id", await badType.ErrorKeysAsync());
        Assert.Equal(0, await factory.ThreeWayCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Execute_WithAnOrderOfAnotherTenant_Returns404()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeExecute404");
        var foreign = await factory.SeedProcurementWorldAsync("ThreeExecute404Foreign");
        var other = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var response = await http.PostAsJsonBodyAsync(ThreeWayRoot + "/execute", ExecuteBody(other, 100m));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Execute_WithTheSameIdempotencyKey_RecordsOneMatch()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeIdem");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await http.PostIdempotentAsync(ThreeWayRoot + "/execute", ExecuteBody(scenario, 100m), "three-key-1");
        using var second = await http.PostIdempotentAsync(ThreeWayRoot + "/execute", ExecuteBody(scenario, 100m), "three-key-1");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(1, await factory.ThreeWayCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Index_ListsTheMatchesOfTheTenantWithTheGridQuery()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeIndex");
        var foreign = await factory.SeedProcurementWorldAsync("ThreeIndexForeign");
        var ok = await factory.AddMatchScenarioAsync(world.Tenant);
        var bad = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 15m);
        var other = await factory.AddMatchScenarioAsync(foreign.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignHttp = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        _ = await http.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(ok, 100m), HttpStatusCode.Created);
        _ = await http.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(bad, 150m), HttpStatusCode.Created);
        _ = await foreignHttp.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(other, 100m), HttpStatusCode.Created);

        var all = await http.ReadDataAsync(ThreeWayRoot);
        var matched = await http.ReadDataAsync(ThreeWayRoot + "?match_status=matched");
        var page = await http.ReadDataAsync(ThreeWayRoot + "?page=1&per_page=1");

        Assert.Equal(2, all.GetArrayLength());
        Assert.Equal(1, matched.GetArrayLength());
        Assert.Equal(1, page.GetArrayLength());
    }

    [Fact]
    public async Task ApproveVariance_OverridesAMatchOutsideTheTolerance()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeApprove");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 15m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var match = await http.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(scenario, 150m), HttpStatusCode.Created);

        var approved = await http.PostForDataAsync($"{ThreeWayRoot}/{match.IdOf()}/approve-variance", new { reason = "Freight surcharge" }, HttpStatusCode.OK);

        Assert.Equal("override_approved", approved.GetProperty("match_status").GetString());
    }

    [Fact]
    public async Task ApproveVariance_RejectsAMatchedAMissingReasonAndUnknownMatches()
    {
        var world = await factory.SeedProcurementWorldAsync("ThreeApprove422");
        var foreign = await factory.SeedProcurementWorldAsync("ThreeApprove404");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        var other = await factory.AddMatchScenarioAsync(foreign.Tenant, invoicePrice: 15m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignHttp = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var matched = await http.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(scenario, 100m), HttpStatusCode.Created);
        var foreignMatch = await foreignHttp.PostForDataAsync(ThreeWayRoot + "/execute", ExecuteBody(other, 150m), HttpStatusCode.Created);

        var nothing = await http.PostAsJsonBodyAsync($"{ThreeWayRoot}/{matched.IdOf()}/approve-variance", new { reason = "Not needed" });
        var noReason = await http.PostAsJsonBodyAsync($"{ThreeWayRoot}/{matched.IdOf()}/approve-variance", new { });
        var unknown = await http.PostAsJsonBodyAsync($"{ThreeWayRoot}/{Guid.NewGuid()}/approve-variance", new { reason = "Whatever" });
        var hijack = await http.PostAsJsonBodyAsync($"{ThreeWayRoot}/{foreignMatch.IdOf()}/approve-variance", new { reason = "Whatever" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Contains("reason", await noReason.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hijack.StatusCode);
    }

    private static object ExecuteBody(MatchScenario scenario, decimal total) => new
    {
        purchase_order_id = scenario.Order,
        purchase_receipt_id = scenario.Receipt,
        passive_invoice_id = scenario.Invoice,
        invoice_total_amount = total,
    };
}
