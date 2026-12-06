// <copyright file="ProcurementPurchaseOrdersOverdueTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementPurchaseOrdersOverdueTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string OverdueRoot = OrdersRoot + "/overdue";

    [Fact]
    public async Task Overdue_ListsTheOpenOrdersWhoseDeliveryDatePassedWithTheirLines()
    {
        var world = await factory.SeedProcurementWorldAsync("PoOverdue");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var late = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        var lineId = Assert.Single(await factory.LineIdsAsync(late));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(OverdueRoot);
        var row = Assert.Single(rows.EnumerateArray());

        Assert.Equal(late.ToString(), row.GetProperty("order").Id());
        Assert.InRange(row.GetProperty("days_overdue").GetInt32(), 4, 6);
        Assert.Equal([lineId.ToString()], row.GetProperty("overdue_line_ids").EnumerateArray().Select(id => id.GetString()));
        Assert.Equal((0, true), (row.GetProperty("reminder_count").GetInt32(), row.GetProperty("next_reminder_due").GetBoolean()));
        Assert.Equal("sent", row.GetProperty("order").GetProperty("status").GetString());
        Assert.Equal(1, row.GetProperty("order").GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task Overdue_ListsTheLongestDelayFirstAndKeepsConfirmedOrders()
    {
        var world = await factory.SeedProcurementWorldAsync("PoOverdueOrder");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var shorter = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -3);
        var longer = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Confirmed, expectedOffset: -9);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(OverdueRoot);

        Assert.Equal([longer.ToString(), shorter.ToString()], rows.EnumerateArray().Select(row => row.GetProperty("order").Id()));
    }

    [Fact]
    public async Task Overdue_SkipsOrdersThatAreNotLateNotOpenOrWithoutOpenLines()
    {
        var world = await factory.SeedProcurementWorldAsync("PoOverdueSkip");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: 5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved, expectedOffset: -5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Draft, expectedOffset: -5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Cancelled, expectedOffset: -5);
        var closed = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        await factory.ForceAsync<PurchaseOrderLine>(Assert.Single(await factory.LineIdsAsync(closed)), nameof(PurchaseOrderLine.IsClosed), value: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(OverdueRoot);

        Assert.Equal(0, rows.GetArrayLength());
    }

    [Fact]
    public async Task Overdue_IsEmptyWithoutOrders()
    {
        var world = await factory.SeedProcurementWorldAsync("PoOverdueNone");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(OverdueRoot);

        Assert.Equal(JsonValueKind.Array, rows.ValueKind);
        Assert.Equal(0, rows.GetArrayLength());
    }

    [Fact]
    public async Task Overdue_IsReadableByAReadOnlyUserAndDeniedToOthers()
    {
        var world = await factory.SeedProcurementWorldAsync("PoOverdueAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousResponse = await anonymous.GetAtAsync(OverdueRoot);
        using var deniedResponse = await denied.GetAtAsync(OverdueRoot);
        using var readerResponse = await reader.GetAtAsync(OverdueRoot);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerResponse.StatusCode);
    }
}
