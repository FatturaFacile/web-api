// <copyright file="ProcurementDocumentFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementInsightsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementDocumentFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Show_OfAnOrderReturnsTheAnchorTheNodesAndTheQuantities()
    {
        var world = await factory.SeedProcurementWorldAsync("FlOrder");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{DocumentFlowRoot}/purchase_order/{order}");

        Assert.Equal(("purchase_order", order.ToString()), (data.GetProperty("anchor").GetProperty("type").GetString(), data.GetProperty("anchor").GetProperty("id").GetString()));
        var node = Assert.Single(data.GetProperty("nodes").EnumerateArray());
        Assert.Equal(($"purchase_order:{order}", true, "approved"), (node.GetProperty("key").GetString(), node.GetProperty("is_anchor").GetBoolean(), node.GetProperty("status").GetString()));
        Assert.Equal(0, data.GetProperty("edges").GetArrayLength());
        Assert.Equal(("10.0000", "0.0000", "10.0000"), (data.GetProperty("quantities").GetProperty("ordered").GetString(), data.GetProperty("quantities").GetProperty("received").GetString(), data.GetProperty("quantities").GetProperty("remaining").GetString()));
        Assert.Single(data.GetProperty("orders").EnumerateArray());
    }

    [Fact]
    public async Task Show_OfAnUnknownDocumentIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("FlUnknown");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{DocumentFlowRoot}/purchase_order/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Show_OfAnOrderOfAnotherTenantIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("FlForeign");
        var foreign = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        var order = await factory.AddProcurementOrderAsync(world.Foreign, foreign, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{DocumentFlowRoot}/purchase_order/{order}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Show_OfAnUnsupportedTypeIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("FlType");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{DocumentFlowRoot}/banana/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("procurement", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Show_WithAnIdentifierThatIsNotAGuidIsNotRouted()
    {
        var world = await factory.SeedProcurementWorldAsync("FlRoute");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{DocumentFlowRoot}/purchase_order/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
