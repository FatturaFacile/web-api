// <copyright file="InventoryWeighbridgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryWeighbridgeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryWeighbridgeSupport.Root;

    [Fact]
    public async Task Vehicles_AreCreatedValidatedAndListedByPlate()
    {
        var world = await factory.SeedInventoryWorldAsync("WbVehicles");
        var contact = await factory.AddContactAsync(world.Tenant, "Haulier SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var zed = await client.PostAsJsonAsync($"{Root}/vehicles", new { license_plate = "ZZ-1" });
        using var full = await client.PostAsJsonAsync($"{Root}/vehicles", new { license_plate = "AA-1", card_number = "C-1", contact_id = contact, stored_tare_kg = 7400.5m, tare_recorded_on = "2026-03-01", notes = "Tipper" });
        using var duplicate = await client.PostAsJsonAsync($"{Root}/vehicles", new { license_plate = "AA-1" });
        using var empty = await client.PostAsJsonAsync($"{Root}/vehicles", new { });
        using var invalid = await client.PostAsJsonAsync($"{Root}/vehicles", new { license_plate = new string('p', 31), card_number = new string('c', 51), contact_id = Guid.NewGuid(), stored_tare_kg = 0, notes = new string('n', 2001) });
        using var typed = await client.PostAsJsonAsync($"{Root}/vehicles", new { license_plate = 5, tare_recorded_on = "later" });
        using var list = await client.GetAtAsync($"{Root}/vehicles");
        using var values = await client.GetAtAsync($"{Root}/vehicles?grid_values=license_plate");

        Assert.Equal(HttpStatusCode.Created, zed.StatusCode);
        var created = await full.DataAsync();
        Assert.Equal(("AA-1", 7400.5m, "2026-03-01", true), (created.GetProperty("license_plate").GetString(), created.GetProperty("stored_tare_kg").GetDecimal(), created.GetProperty("tare_recorded_on").GetString(), created.GetProperty("is_active").GetBoolean()));
        (await duplicate.ReadJsonAsync()).AssertErrors("license_plate");
        (await empty.ReadJsonAsync()).AssertErrors("license_plate");
        (await invalid.ReadJsonAsync()).AssertErrors("license_plate", "card_number", "contact_id", "stored_tare_kg", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(["AA-1", "ZZ-1"], (await list.DataAsync()).EnumerateArray().Select(v => v.GetProperty("license_plate").GetString()).ToList());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Readings_AreStored_AndTheLatestOfADeviceIsRead()
    {
        var world = await factory.SeedInventoryWorldAsync("WbReadings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var older = await client.PostAsJsonAsync($"{Root}/readings", new { device_code = "SCALE-1", weight_kg = 10000.5, is_stable = false, read_at = "2026-03-01T10:00:00Z" });
        using var newer = await client.PostAsJsonAsync($"{Root}/readings", new { device_code = "SCALE-1", weight_kg = 12000 });
        using var latest = await client.GetAtAsync($"{Root}/readings/latest?device_code=SCALE-1");
        using var other = await client.GetAtAsync($"{Root}/readings/latest?device_code=SCALE-2");
        using var noCode = await client.GetAtAsync($"{Root}/readings/latest");
        using var longCode = await client.GetAtAsync($"{Root}/readings/latest?device_code={new string('d', 51)}");
        using var invalid = await client.PostAsJsonAsync($"{Root}/readings", new { weight_kg = -1 });

        Assert.Equal(HttpStatusCode.Created, older.StatusCode);
        Assert.False((await older.DataAsync()).GetProperty("is_stable").GetBoolean());
        Assert.True((await newer.DataAsync()).GetProperty("is_stable").GetBoolean());
        Assert.Equal(12000m, (await latest.DataAsync()).GetProperty("weight_kg").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        (await noCode.ReadJsonAsync()).AssertErrors("device_code");
        (await longCode.ReadJsonAsync()).AssertErrors("device_code");
        (await invalid.ReadJsonAsync()).AssertErrors("device_code", "weight_kg");
    }

    [Fact]
    public async Task Tickets_WeighTwice_TheHeavierWeightIsTheGross_AndTheStoredTareSparesThePass()
    {
        var world = await factory.SeedInventoryWorldAsync("WbTickets");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var vehicle = await CreateVehicleAsync(client, "TK-1", 7000m);
        var plain = await CreateVehicleAsync(client, "TK-2", null);
        using var reading = await client.PostAsJsonAsync($"{Root}/readings", new { device_code = "S", weight_kg = 25000 });
        var readingId = (await reading.DataAsync()).GetProperty("id").GetString();

        using var outbound = await client.PostAsJsonAsync($"{Root}/tickets", new { weighbridge_vehicle_id = vehicle, direction = "outbound", weight_kg = 7100.4004m });
        var first = await outbound.DataAsync();
        Assert.Equal(HttpStatusCode.Created, outbound.StatusCode);
        Assert.Equal(("open", 7100.4m), (first.GetProperty("status").GetString(), first.GetProperty("first_weight_kg").GetDecimal()));
        Assert.StartsWith("WB-", first.GetProperty("ticket_number").GetString(), StringComparison.Ordinal);
        var id = first.GetProperty("id").GetString();

        using var second = await client.PostAsJsonAsync($"{Root}/tickets/{id}/second-weighing", new { reading_id = readingId });
        var closed = await second.DataAsync();
        Assert.Equal(("closed", 25000m, 7100.4m, 17899.6m), (closed.GetProperty("status").GetString(), closed.GetProperty("gross_kg").GetDecimal(), closed.GetProperty("tare_kg").GetDecimal(), closed.GetProperty("net_kg").GetDecimal()));
        using var closedAgain = await client.PostAsJsonAsync($"{Root}/tickets/{id}/second-weighing", new { weight_kg = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closedAgain.StatusCode);

        using var inbound = await client.PostAsJsonAsync($"{Root}/tickets", new { weighbridge_vehicle_id = vehicle, direction = "inbound", weight_kg = 20000, reading_id = readingId });
        var inboundId = (await inbound.DataAsync()).GetProperty("id").GetString();
        Assert.Equal(25000m, (await inbound.DataAsync()).GetProperty("first_weight_kg").GetDecimal());
        using var stored = await client.PostAsJsonAsync($"{Root}/tickets/{inboundId}/second-weighing", new { use_stored_tare = true });
        var viaTare = await stored.DataAsync();
        Assert.Equal((true, 25000m, 7000m, 18000m), (viaTare.GetProperty("used_stored_tare").GetBoolean(), viaTare.GetProperty("gross_kg").GetDecimal(), viaTare.GetProperty("tare_kg").GetDecimal(), viaTare.GetProperty("net_kg").GetDecimal()));

        using var lightFirst = await client.PostAsJsonAsync($"{Root}/tickets", new { weighbridge_vehicle_id = plain, direction = "inbound", weight_kg = 5000 });
        var lightId = (await lightFirst.DataAsync()).GetProperty("id").GetString();
        using var noTare = await client.PostAsJsonAsync($"{Root}/tickets/{lightId}/second-weighing", new { use_stored_tare = true });
        using var noWeight = await client.PostAsJsonAsync($"{Root}/tickets/{lightId}/second-weighing", new { });
        using var ghostReading = await client.PostAsJsonAsync($"{Root}/tickets/{lightId}/second-weighing", new { reading_id = Guid.NewGuid() });
        using var unknown = await client.PostAsJsonAsync($"{Root}/tickets/{Guid.NewGuid()}/second-weighing", new { weight_kg = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTare.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWeight.StatusCode);
        (await ghostReading.ReadJsonAsync()).AssertErrors("reading_id");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        Assert.Equal(3, await CountAsync(client, string.Empty));
        Assert.Equal(1, await CountAsync(client, "?status=open"));
        Assert.Equal(2, await CountAsync(client, "?status=closed"));
        using var badStatus = await client.GetAtAsync($"{Root}/tickets?status=lost");
        (await badStatus.ReadJsonAsync()).AssertErrors("status");
    }

    [Fact]
    public async Task Tickets_RefuseInvalidOpenings()
    {
        var world = await factory.SeedInventoryWorldAsync("WbOpen");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var vehicle = await CreateVehicleAsync(client, "OP-1", null);

        using var empty = await client.PostAsJsonAsync($"{Root}/tickets", new { });
        using var invalid = await client.PostAsJsonAsync($"{Root}/tickets", new { weighbridge_vehicle_id = Guid.NewGuid(), direction = "sideways", contact_id = Guid.NewGuid(), stock_item_id = Guid.NewGuid(), weight_kg = 0, reading_id = Guid.NewGuid() });
        using var noWeight = await client.PostAsJsonAsync($"{Root}/tickets", new { weighbridge_vehicle_id = vehicle, direction = "inbound" });

        (await empty.ReadJsonAsync()).AssertErrors("weighbridge_vehicle_id", "direction");
        (await invalid.ReadJsonAsync()).AssertErrors("weighbridge_vehicle_id", "direction", "contact_id", "stock_item_id", "weight_kg", "reading_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noWeight.StatusCode);
    }

    [Fact]
    public async Task Bill_ConvertsTheNetWeightToTheBillingUnit_OnTheDeliveryNoteLine()
    {
        var world = await factory.SeedInventoryWorldAsync("WbBill");
        var contact = await factory.AddContactAsync(world.Tenant, "Quarry Buyer SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var vehicle = await CreateVehicleAsync(client, "BL-1", null);
        var kg = await ClosedTicketAsync(client, vehicle);
        var tonnes = await ClosedTicketAsync(client, vehicle);
        var cubic = await ClosedTicketAsync(client, vehicle);
        var open = (await (await client.PostAsJsonAsync($"{Root}/tickets", new { weighbridge_vehicle_id = vehicle, direction = "inbound", weight_kg = 9 })).DataAsync()).GetProperty("id").GetString();
        var lineKg = await factory.AddDeliveryLineAsync(world.Tenant, contact);
        var lineT = await factory.AddDeliveryLineAsync(world.Tenant, contact);
        var lineM = await factory.AddDeliveryLineAsync(world.Tenant, contact);
        var invoiced = await factory.AddDeliveryLineAsync(world.Tenant, contact, invoiced: true);

        using var billedKg = await client.PostAsJsonAsync($"{Root}/tickets/{kg}/bill", new { delivery_note_item_id = lineKg, billing_uom = "kg" });
        using var billedT = await client.PostAsJsonAsync($"{Root}/tickets/{tonnes}/bill", new { delivery_note_item_id = lineT, billing_uom = "t" });
        using var billedM = await client.PostAsJsonAsync($"{Root}/tickets/{cubic}/bill", new { delivery_note_item_id = lineM, billing_uom = "m3", density_kg_m3 = 1600 });
        using var again = await client.PostAsJsonAsync($"{Root}/tickets/{kg}/bill", new { delivery_note_item_id = lineT, billing_uom = "kg" });
        using var notClosed = await client.PostAsJsonAsync($"{Root}/tickets/{open}/bill", new { delivery_note_item_id = lineT, billing_uom = "kg" });

        Assert.Equal((billedKg.StatusCode, billedT.StatusCode, billedM.StatusCode), (HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK));
        Assert.Equal(("billed", 8000m, "kg"), ((await billedKg.DataAsync()).GetProperty("status").GetString(), (await billedKg.DataAsync()).GetProperty("billed_quantity").GetDecimal(), (await billedKg.DataAsync()).GetProperty("billing_uom").GetString()));
        Assert.Equal(8m, (await billedT.DataAsync()).GetProperty("billed_quantity").GetDecimal());
        Assert.Equal(5m, (await billedM.DataAsync()).GetProperty("billed_quantity").GetDecimal());
        var (weighedQuantity, weighedUom, weighedTicket) = await factory.DeliveryLineAsync(lineKg);
        Assert.Equal((8000m, "kg", Guid.Parse(kg!)), (weighedQuantity, weighedUom, weighedTicket!.Value));
        Assert.Equal(8m, (await factory.DeliveryLineAsync(lineT)).Quantity);
        Assert.Equal("m3", (await factory.DeliveryLineAsync(lineM)).Uom);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notClosed.StatusCode);

        var noDensity = await ClosedTicketAsync(client, vehicle);
        using var cubicNoDensity = await client.PostAsJsonAsync($"{Root}/tickets/{noDensity}/bill", new { delivery_note_item_id = lineM, billing_uom = "m3" });
        using var invalid = await client.PostAsJsonAsync($"{Root}/tickets/{noDensity}/bill", new { delivery_note_item_id = Guid.NewGuid(), billing_uom = "lb" });
        using var empty = await client.PostAsJsonAsync($"{Root}/tickets/{noDensity}/bill", new { });
        using var onInvoiced = await client.PostAsJsonAsync($"{Root}/tickets/{noDensity}/bill", new { delivery_note_item_id = invoiced, billing_uom = "kg" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/tickets/{Guid.NewGuid()}/bill", new { delivery_note_item_id = lineM, billing_uom = "kg" });
        (await cubicNoDensity.ReadJsonAsync()).AssertErrors("density_kg_m3");
        (await invalid.ReadJsonAsync()).AssertErrors("delivery_note_item_id", "billing_uom");
        (await empty.ReadJsonAsync()).AssertErrors("delivery_note_item_id", "billing_uom");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onInvoiced.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        var flat = await ClosedTicketAsync(client, vehicle, first: 100m, second: 100m);
        using var zero = await client.PostAsJsonAsync($"{Root}/tickets/{flat}/bill", new { delivery_note_item_id = lineKg, billing_uom = "kg" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsTheModule_AndWriteAccessToChange()
    {
        var world = await factory.SeedInventoryWorldAsync("WbAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var list = await reader.GetAtAsync($"{Root}/vehicles");
        using var store = await reader.PostAsJsonAsync($"{Root}/vehicles", new { license_plate = "X" });
        using var deniedList = await denied.GetAtAsync($"{Root}/tickets");

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
    }

    private static async Task<Guid> CreateVehicleAsync(HttpClient client, string plate, decimal? tare)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/vehicles", new { license_plate = plate, stored_tare_kg = tare });
        return Guid.Parse((await response.DataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string?> ClosedTicketAsync(HttpClient client, Guid vehicle, decimal first = 10000m, decimal second = 2000m)
    {
        using var opened = await client.PostAsJsonAsync($"{Root}/tickets", new { weighbridge_vehicle_id = vehicle, direction = "outbound", weight_kg = first });
        var id = (await opened.DataAsync()).GetProperty("id").GetString();
        using var closed = await client.PostAsJsonAsync($"{Root}/tickets/{id}/second-weighing", new { weight_kg = second });
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        return id;
    }

    private static async Task<int> CountAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Root}/tickets{query}");
        return (await response.DataAsync()).GetArrayLength();
    }
}
