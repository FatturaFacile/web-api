// <copyright file="WmsManifestsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Carrier manifests and shipment cancellation.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class WmsManifestsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Shipments = "/api/v1/wms/shipments";
    private const string Manifests = "/api/v1/wms/manifests";

    [Fact]
    public async Task CloseShowPrintAndDispatch_MoveTheShipmentsOfTheCarrierOut()
    {
        var world = await factory.SeedInvoicingWorldAsync("WmFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var carrier = await factory.AddShippingCarrierAsync(world.Tenant, "DHL");
        var service = await CreateServiceAsync(client, carrier);
        var staging = await factory.AddFloorBinAsync(world.Tenant, floor.Zone, "ST1", "staging");
        var close = new { warehouse_id = floor.Warehouse, shipping_carrier_id = carrier };

        using var empty = await client.PostAsJsonAsync($"{Manifests}/close", close);
        using var invalid = await client.PostAsJsonAsync($"{Manifests}/close", new { });
        var shipment = await ShipAsync(client, floor, service, staging);

        // A manifest takes the labelled shipments only: printing the label of a draft one labels it
        using var label = await client.GetAsync(new Uri($"{Shipments}/{shipment}/label", UriKind.Relative));
        using var closed = await client.PostAsJsonAsync($"{Manifests}/close", close);
        var manifest = await closed.ReportDataAsync();
        var id = manifest.GetProperty("id").GetString();
        using var cancel = await client.PostAsJsonAsync($"{Shipments}/{shipment}/cancel", new { });
        using var listed = await client.GetAsync(new Uri($"{Manifests}?status=closed&shipping_carrier_id={carrier}", UriKind.Relative));
        using var badFilter = await client.GetAsync(new Uri($"{Manifests}?status=open", UriKind.Relative));
        using var shown = await client.GetAsync(new Uri($"{Manifests}/{id}", UriKind.Relative));
        using var pdf = await client.GetAsync(new Uri($"{Manifests}/{id}/document", UriKind.Relative));
        using var html = await client.GetAsync(new Uri($"{Manifests}/{id}/document?format=html", UriKind.Relative));
        using var dispatched = await client.PostAsJsonAsync($"{Manifests}/{id}/dispatch", new { });
        using var missing = await client.GetAsync(new Uri($"{Manifests}/{Guid.NewGuid()}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "shipping_carrier_id");
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        Assert.Equal(1, manifest.GetProperty("shipments_count").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
        Assert.Equal(1, (await listed.ReportDataAsync()).GetArrayLength());
        (await badFilter.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal("manifested", (await shown.ReportDataAsync()).GetProperty("shipments")[0].GetProperty("status").GetString());
        Assert.StartsWith("%PDF", await pdf.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("<table>", (await html.ReportDataAsync()).GetProperty("html").GetString(), StringComparison.Ordinal);
        Assert.Equal("dispatched", (await dispatched.ReportDataAsync()).GetProperty("shipments")[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0m, await factory.StockOnHandAsync(staging, floor.Fast));
    }

    [Fact]
    public async Task Cancel_FreesTheUnitsAndCannotRunTwice()
    {
        var world = await factory.SeedInvoicingWorldAsync("WmCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var service = await CreateServiceAsync(client, await factory.AddShippingCarrierAsync(world.Tenant, "DHL"));
        var staging = await factory.AddFloorBinAsync(world.Tenant, floor.Zone, "ST1", "staging");
        var shipment = await ShipAsync(client, floor, service, staging);

        using var cancelled = await client.PostAsJsonAsync($"{Shipments}/{shipment}/cancel", new { });
        using var again = await client.PostAsJsonAsync($"{Shipments}/{shipment}/cancel", new { });
        using var missing = await client.PostAsJsonAsync($"{Shipments}/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static async Task<string> ShipAsync(HttpClient client, WmsFloorWorld floor, Guid service, Guid staging)
    {
        var pallet = await client.CreateUnitAsync(floor, "euro_pallet", floor.Storage);
        using var pack = await client.UnitActionAsync(pallet, "pack", new { stock_item_id = floor.Fast, quantity = 4 });
        using var move = await client.UnitActionAsync(pallet, "move", new { destination_bin_id = staging });
        using var created = await client.PostAsJsonAsync(Shipments, new
        {
            warehouse_id = floor.Warehouse,
            carrier_service_id = service,
            load_unit_ids = new[] { pallet },
            recipient = new { name = "Muster AG", address = "Bahnhofstrasse 1", postal_code = "8001", city = "Zurich" },
            destination_country = "CH",
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        return (await created.ReportDataAsync()).GetProperty("id").GetString()!;
    }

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
