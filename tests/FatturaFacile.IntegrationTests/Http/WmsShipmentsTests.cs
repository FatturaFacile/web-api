// <copyright file="WmsShipmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Shipments from staged units to dispatch.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class WmsShipmentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Shipments = "/api/v1/wms/shipments";

    private static readonly object Recipient = new { name = "Muster AG", address = "Bahnhofstrasse 1", postal_code = "8001", city = "Zurich" };

    [Fact]
    public async Task CreateLabelAndDispatch_IssueTheStockAndShipTheUnits()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var staging = await factory.AddFloorBinAsync(world.Tenant, floor.Zone, "ST1", "staging");
        var service = await CreateServiceAsync(client, await factory.AddShippingCarrierAsync(world.Tenant, "DHL"));
        var pallet = await client.CreateUnitAsync(floor, "euro_pallet", floor.Storage);
        using var pack = await client.UnitActionAsync(pallet, "pack", new { stock_item_id = floor.Fast, quantity = 4 });

        using var notStaged = await client.PostAsJsonAsync(Shipments, Body(floor.Warehouse, service, pallet));
        using var move = await client.UnitActionAsync(pallet, "move", new { destination_bin_id = staging });
        using var created = await client.PostAsJsonAsync(Shipments, Body(floor.Warehouse, service, pallet));
        var shipment = await created.ReportDataAsync();
        var id = shipment.GetProperty("id").GetString();
        using var twice = await client.PostAsJsonAsync(Shipments, Body(floor.Warehouse, service, pallet));
        using var early = await client.PostAsJsonAsync($"{Shipments}/{id}/dispatch", new { });
        using var zpl = await client.GetAsync(new Uri($"{Shipments}/{id}/label", UriKind.Relative));
        using var pdf = await client.GetAsync(new Uri($"{Shipments}/{id}/label?format=pdf", UriKind.Relative));
        using var badFormat = await client.GetAsync(new Uri($"{Shipments}/{id}/label?format=png", UriKind.Relative));
        using var inUse = await client.DeleteAsync(new Uri($"/api/v1/wms/carrier-services/{service}", UriKind.Relative));
        using var dispatched = await client.PostAsJsonAsync($"{Shipments}/{id}/dispatch", new { });
        using var reprint = await client.GetAsync(new Uri($"{Shipments}/{id}/label", UriKind.Relative));
        using var shown = await client.GetAsync(new Uri($"{Shipments}/{id}", UriKind.Relative));
        using var listed = await client.GetAsync(new Uri($"{Shipments}?status=dispatched&warehouse_id={floor.Warehouse}&search=shp", UriKind.Relative));
        using var missing = await client.GetAsync(new Uri($"{Shipments}/{Guid.NewGuid()}", UriKind.Relative));

        (await notStaged.ReadJsonAsync()).AssertErrors("load_unit_ids");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("draft", 1, 0), (shipment.GetProperty("status").GetString(), shipment.GetProperty("pallets_count").GetInt32(), shipment.GetProperty("parcels_count").GetInt32()));
        Assert.Equal(1, shipment.GetProperty("waybill_data").GetProperty("goods").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.StartsWith("^XA", await zpl.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.StartsWith("%PDF-1.4", await pdf.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        (await badFormat.ReadJsonAsync()).AssertErrors("format");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inUse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, dispatched.StatusCode);
        Assert.Equal("dispatched", (await shown.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reprint.StatusCode);
        Assert.Equal(1, (await listed.ReportDataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0m, await factory.StockOnHandAsync(staging, floor.Fast));
    }

    [Fact]
    public async Task Store_RefusesMissingAndUnknownValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WsInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);

        using var empty = await client.PostAsJsonAsync(Shipments, new { });
        using var unknown = await client.PostAsJsonAsync(Shipments, Body(floor.Warehouse, Guid.NewGuid(), Guid.NewGuid()));

        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "carrier_service_id", "load_unit_ids", "recipient.name", "destination_country");
        (await unknown.ReadJsonAsync()).AssertErrors("carrier_service_id");
    }

    private static object Body(Guid warehouse, Guid service, Guid unit) => new
    {
        warehouse_id = warehouse,
        carrier_service_id = service,
        load_unit_ids = new[] { unit },
        recipient = Recipient,
        destination_country = "ch",
    };

    private static async Task<Guid> CreateServiceAsync(HttpClient client, Guid carrier)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/wms/carrier-services", new
        {
            shipping_carrier_id = carrier,
            code = "STD",
            name = "Standard",
            volumetric_divisor = 5000,
            currency = "EUR",
            rate_card = new[] { new { zone = "CH", max_weight_kg = 1000, price = 25 } },
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }
}
