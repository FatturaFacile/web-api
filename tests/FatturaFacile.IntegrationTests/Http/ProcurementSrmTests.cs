// <copyright file="ProcurementSrmTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementInsightsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementSrmTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Dashboard_SummarisesTheOrdersTheSpendAndTheSuppliers()
    {
        var world = await factory.SeedProcurementWorldAsync("SrmDash");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var beta = await factory.AddSupplierAsync(world.Tenant, "B", "Beta");
        var late = await factory.AddProcurementOrderAsync(world.Tenant, alpha, PurchaseOrderStatus.Approved, expectedOffset: -5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, beta, PurchaseOrderStatus.Sent, expectedOffset: 5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, beta, PurchaseOrderStatus.Draft);
        var foreign = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        _ = await factory.AddProcurementOrderAsync(world.Foreign, foreign, PurchaseOrderStatus.Approved, expectedOffset: -5);
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, alpha, "DURC", 10);
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, alpha, "OLD", -2);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{SrmRoot}/dashboard");

        var orders = data.GetProperty("orders");
        Assert.Equal((2, 1), (orders.GetProperty("open").GetInt32(), orders.GetProperty("overdue").GetInt32()));
        Assert.Equal("200.00", Assert.Single(orders.GetProperty("open_value").EnumerateObject()).Value.GetString());
        var overdue = Assert.Single(orders.GetProperty("overdue_list").EnumerateArray());
        Assert.Equal((late.ToString(), "Alpha"), (overdue.GetProperty("purchase_order_id").GetString(), overdue.GetProperty("supplier_name").GetString()));
        Assert.Equal(2, data.GetProperty("spend").GetProperty("by_supplier").GetArrayLength());
        var suppliers = data.GetProperty("suppliers");
        Assert.Equal((1, 1), (suppliers.GetProperty("expiring_documents").GetInt32(), suppliers.GetProperty("expired_documents").GetInt32()));
        Assert.Equal(0, data.GetProperty("blocked_invoices").GetProperty("count").GetInt32());
        Assert.Equal(0, data.GetProperty("requisitions").GetProperty("pending_approval").GetInt32());
        Assert.Equal(0, data.GetProperty("scorecards").GetProperty("top").GetArrayLength());
    }

    [Fact]
    public async Task Dashboard_AnExplicitPeriodIsEchoed()
    {
        var world = await factory.SeedProcurementWorldAsync("SrmDashPeriod");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{SrmRoot}/dashboard?from=2026-01-01&to=2026-03-31");

        Assert.Equal(("2026-01-01", "2026-03-31"), (data.GetProperty("period").GetProperty("from").GetString(), data.GetProperty("period").GetProperty("to").GetString()));
    }

    [Fact]
    public async Task Dashboard_AnInvalidPeriodIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("SrmDash422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{SrmRoot}/dashboard?from=2026-06-01&to=2026-05-01");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("to", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Scorecards_ListsTheSuppliersWithActivityInThePeriodWithPagingMeta()
    {
        var world = await factory.SeedProcurementWorldAsync("SrmCards");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var beta = await factory.AddSupplierAsync(world.Tenant, "B", "Beta");
        _ = await factory.AddSupplierAsync(world.Tenant, "C", "Idle");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, alpha, PurchaseOrderStatus.Approved);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, beta, PurchaseOrderStatus.Approved);
        var foreign = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        _ = await factory.AddProcurementOrderAsync(world.Foreign, foreign, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{SrmRoot}/scorecards?sort=name&direction=asc&per_page=1&page=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.Equal("Beta", Assert.Single(body.GetProperty("data").EnumerateArray()).GetProperty("supplier_name").GetString());
        var meta = body.GetProperty("meta");
        Assert.Equal((2, 2, 1), (meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32(), meta.GetProperty("per_page").GetInt32()));
    }

    [Fact]
    public async Task Scorecards_FiltersBySearchAndTier()
    {
        var world = await factory.SeedProcurementWorldAsync("SrmCardsFilter");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, alpha, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var found = await http.ReadDataAsync($"{SrmRoot}/scorecards?search=alp");
        var missing = await http.ReadDataAsync($"{SrmRoot}/scorecards?search=zzz");
        var tier = await http.ReadDataAsync($"{SrmRoot}/scorecards?tier=A");

        Assert.Equal(1, found.GetArrayLength());
        Assert.Equal(0, missing.GetArrayLength());
        Assert.Equal(0, tier.GetArrayLength());
    }

    [Theory]
    [InlineData("tier=E", "tier")]
    [InlineData("sort=price", "sort")]
    [InlineData("direction=up", "direction")]
    [InlineData("page=0", "page")]
    [InlineData("per_page=101", "per_page")]
    [InlineData("per_page=abc", "per_page")]
    public async Task Scorecards_InvalidInputIsRejectedWith422(string query, string field)
    {
        var world = await factory.SeedProcurementWorldAsync("SrmCards422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{SrmRoot}/scorecards?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains(field, await response.ErrorKeysAsync());
    }
}
