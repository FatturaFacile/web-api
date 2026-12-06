// <copyright file="ProcurementAnalyticsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementInsightsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementAnalyticsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Spend_SumsTheCommittedOrdersBySupplierAndIgnoresDraftsAndOtherTenants()
    {
        var world = await factory.SeedProcurementWorldAsync("AnSpend");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var beta = await factory.AddSupplierAsync(world.Tenant, "B", "Beta");
        var foreign = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, alpha, PurchaseOrderStatus.Approved);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, alpha, PurchaseOrderStatus.Sent);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, beta, PurchaseOrderStatus.Approved, withLine: false);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, beta, PurchaseOrderStatus.Draft);
        _ = await factory.AddProcurementOrderAsync(world.Foreign, foreign, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{AnalyticsRoot}/spend");

        var rows = data.EnumerateArray().ToList();
        Assert.Equal(["Alpha", "Beta"], rows.Select(r => r.GetProperty("label").GetString()));
        Assert.Equal((alpha.ToString(), 2, "200.00"), (rows[0].GetProperty("key").GetString(), rows[0].GetProperty("orders").GetInt32(), rows[0].GetProperty("spend").GetString()));
        Assert.Equal("0.00", rows[1].GetProperty("spend").GetString());
    }

    [Fact]
    public async Task Spend_AcceptsEveryDimensionAndAnExplicitPeriod()
    {
        var world = await factory.SeedProcurementWorldAsync("AnSpendDim");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var dimension in new[] { "supplier", "category", "cost_center" })
        {
            var data = await http.ReadDataAsync($"{AnalyticsRoot}/spend?dimension={dimension}&from=2020-01-01&to=2020-12-31");

            Assert.Equal(0, data.GetArrayLength());
        }
    }

    [Theory]
    [InlineData("dimension=region", "dimension")]
    [InlineData("from=01-02-2026", "from")]
    [InlineData("from=2026-06-01&to=2026-05-01", "to")]
    public async Task Spend_InvalidInputIsRejectedWith422(string query, string field)
    {
        var world = await factory.SeedProcurementWorldAsync("AnSpend422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{AnalyticsRoot}/spend?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains(field, await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task OpenOrders_ListsTheOrdersThatStillWaitForGoodsWithTheOverdueFlag()
    {
        var world = await factory.SeedProcurementWorldAsync("AnOpen");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var late = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved, expectedOffset: -5);
        var soon = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: 5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Draft);
        _ = await factory.AddProcurementOrderAsync(world.Foreign, await factory.AddSupplierAsync(world.Foreign, "F"), PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{AnalyticsRoot}/open-orders");

        var rows = data.EnumerateArray().ToList();
        Assert.Equal([late.ToString(), soon.ToString()], rows.Select(r => r.GetProperty("purchase_order_id").GetString()));
        Assert.Equal((true, "100.00", "EUR"), (rows[0].GetProperty("is_overdue").GetBoolean(), rows[0].GetProperty("open_value").GetString(), rows[0].GetProperty("currency").GetString()));
        Assert.False(rows[1].GetProperty("is_overdue").GetBoolean());
    }

    [Fact]
    public async Task PriceVariance_WithoutListPricedLinesIsEmpty()
    {
        var world = await factory.SeedProcurementWorldAsync("AnVariance");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{AnalyticsRoot}/price-variance?from=2020-01-01");

        Assert.Equal(0, data.GetArrayLength());
    }

    [Fact]
    public async Task PriceVariance_AnInvalidDateIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("AnVar422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{AnalyticsRoot}/price-variance?to=2026-13-45");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }
}
