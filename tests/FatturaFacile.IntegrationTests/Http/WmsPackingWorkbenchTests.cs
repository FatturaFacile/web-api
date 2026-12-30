// <copyright file="WmsPackingWorkbenchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The packing workbench: the universal scan, the sessions, the parcels with their weighing, closure and labels, the cartonization,
/// the packing list, the closure of a session and the validation of every body.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsPackingWorkbenchTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Packing = "/api/v1/wms/packing";
    private const string Sessions = "/api/v1/wms/packing/sessions";
    private const string Parcels = "/api/v1/wms/packing/parcels";
    private const string Stations = "/api/v1/wms/packing/stations";

    [Fact]
    public async Task Scan_OpensASession_ResumesIt_AndRejectsWhatItCannotFind()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackScan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var station = await StoreStationAsync(client, seeded.Warehouse, "PK-SCAN");
        var number = await OrderNumberAsync(seeded.Express);

        using var opened = await client.PostAsJsonAsync($"{Packing}/scan", new { station_id = station, barcode = number });
        using var resumed = await client.PostAsJsonAsync($"{Packing}/scan", new { station_id = station, barcode = number.ToLowerInvariant() });
        using var unknown = await client.PostAsJsonAsync($"{Packing}/scan", new { station_id = station, barcode = "NO-SUCH-THING" });
        using var noStation = await client.PostAsJsonAsync($"{Packing}/scan", new { station_id = Guid.NewGuid(), barcode = number });
        using var empty = await client.PostAsJsonAsync($"{Packing}/scan", new { station_id = station });
        using var wrongType = await client.PostAsJsonAsync($"{Packing}/scan", new { station_id = 5, barcode = 7 });

        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        var session = await opened.ReportDataAsync();
        Assert.Equal("order", session.GetProperty("resolved_via").GetString());
        Assert.Equal(number, session.GetProperty("order").GetProperty("order_number").GetString());
        Assert.NotEmpty(session.GetProperty("lines").EnumerateArray());
        Assert.NotEmpty(session.GetProperty("packaging_types").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, resumed.StatusCode);
        Assert.Equal(session.GetProperty("id").GetString(), (await resumed.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await noStation.ReadJsonAsync()).AssertErrors("station_id");
        (await empty.ReadJsonAsync()).AssertErrors("barcode");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Sessions_AreListedFilteredAndShown()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var station = await StoreStationAsync(client, seeded.Warehouse, "PK-LIST");
        var session = await ScanAsync(client, station, await OrderNumberAsync(seeded.Express));
        var id = session.GetProperty("id").GetString();

        using var listed = await client.GetAsync(new Uri(Sessions, UriKind.Relative));
        using var open = await client.GetAsync(new Uri($"{Sessions}?status=open", UriKind.Relative));
        using var closed = await client.GetAsync(new Uri($"{Sessions}?status=closed", UriKind.Relative));
        using var badStatus = await client.GetAsync(new Uri($"{Sessions}?status={new string('n', 31)}", UriKind.Relative));
        using var badWave = await client.GetAsync(new Uri($"{Sessions}?wave_id=nope", UriKind.Relative));
        using var shown = await client.GetAsync(new Uri($"{Sessions}/{id}", UriKind.Relative));
        using var missing = await client.GetAsync(new Uri($"{Sessions}/{Guid.NewGuid()}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Contains(id, (await listed.ReportDataAsync()).EnumerateArray().Select(s => s.GetProperty("id").GetString()));
        Assert.Contains(id, (await open.ReportDataAsync()).EnumerateArray().Select(s => s.GetProperty("id").GetString()));
        Assert.DoesNotContain(id, (await closed.ReportDataAsync()).EnumerateArray().Select(s => s.GetProperty("id").GetString()));
        (await badStatus.ReadJsonAsync()).AssertErrors("status");
        (await badWave.ReadJsonAsync()).AssertErrors("wave_id");
        Assert.Equal(id, (await shown.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Parcels_AreAddedChangedWeighedClosedAndDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackParcel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var station = await StoreStationAsync(client, seeded.Warehouse, "PK-PARCEL");
        var session = await ScanAsync(client, station, await OrderNumberAsync(seeded.Express));
        var id = session.GetProperty("id").GetString();
        var line = session.GetProperty("lines")[0].GetProperty("sales_order_line_id").GetString();

        using var unknownCarton = await client.PostAsJsonAsync($"{Sessions}/{id}/parcels", new { packaging_type_code = "NOPE" });
        using var added = await client.PostAsJsonAsync($"{Sessions}/{id}/parcels", new { packaging_type_code = "BOX-M" });
        var parcel = (await added.ReportDataAsync()).GetProperty("id").GetString();
        using var empty = await client.PostAsJsonAsync($"{Parcels}/{parcel}/close", new { });
        using var overPacked = await client.PutAsJsonAsync($"{Parcels}/{parcel}", new { items = new[] { new { sales_order_line_id = line, quantity = 999 } } });
        using var badItem = await client.PutAsJsonAsync($"{Parcels}/{parcel}", new { items = new[] { new { sales_order_line_id = "nope", quantity = 1 } } });
        using var changed = await client.PutAsJsonAsync($"{Parcels}/{parcel}", new { packaging_type_code = "BOX-M", length_cm = 40, width_cm = 30, height_cm = 20, items = new[] { new { sales_order_line_id = line, quantity = 4 } } });
        using var noWeight = await client.PostAsJsonAsync($"{Parcels}/{parcel}/weight", new { source = "scale" });
        using var badSource = await client.PostAsJsonAsync($"{Parcels}/{parcel}/weight", new { source = "guess", weight_kg = 1 });
        using var weighed = await client.PostAsJsonAsync($"{Parcels}/{parcel}/weight", new { source = "manual", weight_kg = 5.25 });
        using var closed = await client.PostAsJsonAsync($"{Parcels}/{parcel}/close", new { label_format = "zpl" });
        using var closedAgain = await client.PostAsJsonAsync($"{Parcels}/{parcel}/close", new { });
        using var changeClosed = await client.PutAsJsonAsync($"{Parcels}/{parcel}", new { length_cm = 10 });
        using var zpl = await client.GetAsync(new Uri($"{Parcels}/{parcel}/label?format=zpl", UriKind.Relative));
        using var pdf = await client.GetAsync(new Uri($"{Parcels}/{parcel}/label?format=pdf", UriKind.Relative));
        using var badFormat = await client.GetAsync(new Uri($"{Parcels}/{parcel}/label?format=gif", UriKind.Relative));
        using var closedDelete = await client.DeleteAsync(new Uri($"{Parcels}/{parcel}", UriKind.Relative));
        using var spare = await client.PostAsJsonAsync($"{Sessions}/{id}/parcels", new { packaging_type_code = "BOX-M" });
        var spareId = (await spare.ReportDataAsync()).GetProperty("id").GetString();
        using var deleted = await client.DeleteAsync(new Uri($"{Parcels}/{spareId}", UriKind.Relative));
        using var gone = await client.GetAsync(new Uri($"{Parcels}/{spareId}/label", UriKind.Relative));
        using var missingParcel = await client.PutAsJsonAsync($"{Parcels}/{Guid.NewGuid()}", new { length_cm = 10 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownCarton.StatusCode);
        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overPacked.StatusCode);
        (await badItem.ReadJsonAsync()).AssertErrors("items.0.sales_order_line_id");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(1, (await changed.ReportDataAsync()).GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWeight.StatusCode);
        (await badSource.ReadJsonAsync()).AssertErrors("source");
        Assert.Equal(HttpStatusCode.OK, weighed.StatusCode);
        Assert.Equal(5.25m, (await weighed.ReportDataAsync()).GetProperty("actual_weight_kg").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.True((await closed.ReportDataAsync()).GetProperty("has_label").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, changeClosed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, zpl.StatusCode);
        Assert.StartsWith("^XA", await zpl.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        (await badFormat.ReadJsonAsync()).AssertErrors("format");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingParcel.StatusCode);
    }

    [Fact]
    public async Task Cartonize_PreviewsAndAppliesAPlan()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackCarton");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var station = await StoreStationAsync(client, seeded.Warehouse, "PK-CARTON");
        var session = await ScanAsync(client, station, await OrderNumberAsync(seeded.Express));
        var id = session.GetProperty("id").GetString();

        using var preview = await client.PostAsJsonAsync($"{Sessions}/{id}/cartonize", new { });
        using var badCodes = await client.PostAsJsonAsync($"{Sessions}/{id}/cartonize", new { carton_codes = new[] { 5 } });
        using var noCartons = await client.PostAsJsonAsync($"{Sessions}/{id}/cartonize", new { carton_codes = new[] { "PALLET" } });
        using var applied = await client.PostAsJsonAsync($"{Sessions}/{id}/cartonize", new { apply = true });
        using var replaced = await client.PostAsJsonAsync($"{Sessions}/{id}/cartonize", new { apply = true, replace_open = true });
        using var missing = await client.PostAsJsonAsync($"{Sessions}/{Guid.NewGuid()}/cartonize", new { });

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var previewed = await preview.ReportDataAsync();
        Assert.False(previewed.GetProperty("applied").GetBoolean());
        Assert.NotEmpty(previewed.GetProperty("plan").GetProperty("parcels").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCodes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCartons.StatusCode);
        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        var created = await applied.ReportDataAsync();
        Assert.True(created.GetProperty("applied").GetBoolean());
        Assert.NotEmpty(created.GetProperty("parcels").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Close_ShipsTheOrder_AndTheListsAreServed()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackClose");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var station = await StoreStationAsync(client, seeded.Warehouse, "PK-CLOSE");
        var session = await ScanAsync(client, station, await OrderNumberAsync(seeded.Express));
        var id = session.GetProperty("id").GetString();

        using var noParcels = await client.PostAsJsonAsync($"{Sessions}/{id}/close", new { });
        using var cartonized = await client.PostAsJsonAsync($"{Sessions}/{id}/cartonize", new { apply = true });
        Assert.Equal(HttpStatusCode.OK, cartonized.StatusCode);
        using var badFormat = await client.PostAsJsonAsync($"{Sessions}/{id}/close", new { label_format = "gif" });
        using var closed = await client.PostAsJsonAsync($"{Sessions}/{id}/close", new { label_format = "PDF" });
        using var closedAgain = await client.PostAsJsonAsync($"{Sessions}/{id}/close", new { });
        using var cancelled = await client.PostAsync(new Uri($"{Sessions}/{id}/cancel", UriKind.Relative), content: null);
        using var json = await client.GetAsync(new Uri($"{Sessions}/{id}/packing-list", UriKind.Relative));
        using var html = await client.GetAsync(new Uri($"{Sessions}/{id}/packing-list?format=html", UriKind.Relative));
        using var pdf = await client.GetAsync(new Uri($"{Sessions}/{id}/packing-list?format=pdf", UriKind.Relative));
        using var badList = await client.GetAsync(new Uri($"{Sessions}/{id}/packing-list?format=xml", UriKind.Relative));
        using var shown = await client.GetAsync(new Uri($"{Sessions}/{id}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noParcels.StatusCode);
        (await badFormat.ReadJsonAsync()).AssertErrors("label_format");
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        var result = await closed.ReportDataAsync();
        Assert.Equal("closed", result.GetProperty("session").GetProperty("status").GetString());
        Assert.False(string.IsNullOrEmpty(result.GetProperty("delivery_note").GetProperty("number").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, json.StatusCode);
        Assert.NotEmpty((await json.ReportDataAsync()).GetProperty("parcels").EnumerateArray());
        Assert.Equal("text/html", html.Content.Headers.ContentType?.MediaType);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        (await badList.ReadJsonAsync()).AssertErrors("format");
        Assert.Equal("closed", (await shown.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Cancel_ReleasesTheSession_AndTheStationGuardLetsGoOnceFree()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var station = await StoreStationAsync(client, seeded.Warehouse, "PK-CANCEL");
        var session = await ScanAsync(client, station, await OrderNumberAsync(seeded.Express));
        var id = session.GetProperty("id").GetString();

        using var busy = await client.DeleteAsync(new Uri($"{Stations}/{station}", UriKind.Relative));
        using var cancelled = await client.PostAsync(new Uri($"{Sessions}/{id}/cancel", UriKind.Relative), content: null);
        using var cancelledAgain = await client.PostAsync(new Uri($"{Sessions}/{id}/cancel", UriKind.Relative), content: null);
        using var free = await client.DeleteAsync(new Uri($"{Stations}/{station}", UriKind.Relative));
        using var missing = await client.PostAsync(new Uri($"{Sessions}/{Guid.NewGuid()}/cancel", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, busy.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelledAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, free.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Ventilation_FindsTheOrdersThatNeedAnItem_AndValidatesItsBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackVent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknownWave = await client.PostAsJsonAsync($"{Packing}/ventilation", new { wave_id = Guid.NewGuid(), barcode = "WAVE-1" });
        using var noBarcode = await client.PostAsJsonAsync($"{Packing}/ventilation", new { wave_id = Guid.NewGuid() });
        using var badWave = await client.PostAsJsonAsync($"{Packing}/ventilation", new { wave_id = "nope", barcode = "WAVE-1" });
        using var unknownItem = await client.PostAsJsonAsync($"{Packing}/ventilation", new { wave_id = Guid.NewGuid(), barcode = "NO-SUCH-ITEM" });

        (await unknownWave.ReadJsonAsync()).AssertErrors("wave_id");
        (await noBarcode.ReadJsonAsync()).AssertErrors("barcode");
        (await badWave.ReadJsonAsync()).AssertErrors("wave_id");
        (await unknownItem.ReadJsonAsync()).AssertErrors("wave_id");
    }

    [Fact]
    public async Task ForeignCompanies_SeeNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("PackForeign");
        var other = await factory.SeedInvoicingWorldAsync("PackForeignOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var station = await StoreStationAsync(client, seeded.Warehouse, "PK-FOREIGN");
        var session = await ScanAsync(client, station, await OrderNumberAsync(seeded.Express));
        var id = session.GetProperty("id").GetString();
        using var added = await client.PostAsJsonAsync($"{Sessions}/{id}/parcels", new { packaging_type_code = "BOX-S" });
        var parcel = (await added.ReportDataAsync()).GetProperty("id").GetString();

        using var hiddenSession = await foreign.GetAsync(new Uri($"{Sessions}/{id}", UriKind.Relative));
        using var hiddenParcel = await foreign.PostAsJsonAsync($"{Sessions}/{id}/parcels", new { });
        using var hiddenClose = await foreign.PostAsJsonAsync($"{Sessions}/{id}/close", new { });
        using var hiddenCancel = await foreign.PostAsync(new Uri($"{Sessions}/{id}/cancel", UriKind.Relative), content: null);
        using var hiddenList = await foreign.GetAsync(new Uri($"{Sessions}/{id}/packing-list", UriKind.Relative));
        using var hiddenWeight = await foreign.PostAsJsonAsync($"{Parcels}/{parcel}/weight", new { source = "manual", weight_kg = 1 });
        using var hiddenLabel = await foreign.GetAsync(new Uri($"{Parcels}/{parcel}/label", UriKind.Relative));
        using var hiddenDelete = await foreign.DeleteAsync(new Uri($"{Parcels}/{parcel}", UriKind.Relative));
        using var hiddenScan = await foreign.PostAsJsonAsync($"{Packing}/scan", new { station_id = station, barcode = "X" });

        Assert.Equal(HttpStatusCode.NotFound, hiddenSession.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenParcel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenClose.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenCancel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenWeight.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenLabel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenDelete.StatusCode);
        (await hiddenScan.ReadJsonAsync()).AssertErrors("station_id");
    }

    private static async Task<Guid> StoreStationAsync(HttpClient client, Guid warehouse, string code)
    {
        using var stored = await client.PostAsJsonAsync(Stations, new { warehouse_id = warehouse, code, name = "Bench " + code });
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        return (await stored.ReportDataAsync()).GetProperty("id").GetGuid();
    }

    private static async Task<JsonElement> ScanAsync(HttpClient client, Guid station, string barcode)
    {
        using var scanned = await client.PostAsJsonAsync($"{Packing}/scan", new { station_id = station, barcode });
        Assert.Equal(HttpStatusCode.OK, scanned.StatusCode);
        return (await scanned.ReportDataAsync()).Clone();
    }

    private Task<string> OrderNumberAsync(Guid orderId) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<SalesOrder>().IgnoreQueryFilters().Where(o => o.Id == orderId).Select(o => o.OrderNumber).SingleAsync());
}
