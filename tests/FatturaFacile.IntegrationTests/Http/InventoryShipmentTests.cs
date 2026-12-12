// <copyright file="InventoryShipmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryShipmentTests(CarrierFactory factory) : IClassFixture<CarrierFactory>
{
    private const string Carriers = InventoryTestSupport.Root + "/carriers";
    private const string Shipments = InventoryTestSupport.Root + "/shipments";

    [Fact]
    public async Task Store_BooksAShipmentWithALocalCarrier_ThatMakesItsOwnTrackingAndLabel()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });

        using var response = await owner.PostAsJsonAsync(Shipments, new { shipping_carrier_id = carrier.Id(), recipient = InventoryCarrierBodies.Recipient, packages_count = 2, gross_weight_kg = 3.5, stock_packing_list_id = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.DataAsync();
        Assert.Matches(@"^SHP-\d{8}-[A-Z0-9]{6}$", data.GetProperty("shipment_number").GetString());
        Assert.Matches("^OWN-[A-Z0-9]{12}$", data.GetProperty("tracking_number").GetString());
        Assert.Equal(("booked", "html", 2, 3.5m, carrier.Id()), (data.GetProperty("status").GetString(), data.GetProperty("label_format").GetString(), data.GetProperty("packages_count").GetInt32(), Number(data.GetProperty("gross_weight_kg")), data.GetProperty("shipping_carrier_id").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("tracking_url").ValueKind);
        Assert.Equal(("Mario <Rossi>", "Torino", "IT"), (data.GetProperty("recipient").GetProperty("name").GetString(), data.GetProperty("recipient").GetProperty("city").GetString(), data.GetProperty("recipient").GetProperty("country").GetString()));
        var booked = Assert.Single(data.GetProperty("tracking_events").EnumerateArray());
        Assert.Equal(("booked", "system"), (booked.GetProperty("status").GetString(), booked.GetProperty("source").GetString()));
        Assert.False(data.TryGetProperty("label_content", out _));
    }

    [Fact]
    public async Task Store_UsesTheDefaultsOfAParcel_WithoutPackagesOrWeight()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });

        var data = await BookAsync(owner, carrier.Id());

        Assert.Equal(1, data.GetProperty("packages_count").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("gross_weight_kg").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("delivered_at").ValueKind);
    }

    [Fact]
    public async Task Store_BooksThroughTheGatewayOfARealCarrier_AndKeepsTheLabelOfTheFormatAskedFor()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await owner.CreateAsync(Carriers, InventoryCarrierBodies.Ups("UPS-1"));

        var pdf = await BookAsync(owner, carrier.Id(), new { service_code = "express-1", packages_count = 1 });
        var zpl = await BookAsync(owner, carrier.Id(), new { label_format = "zpl" });
        var png = await BookAsync(owner, carrier.Id(), new { label_format = "png" });

        Assert.Equal(("1Z999AA10123456784", "pdf", "https://track.test/1Z999AA10123456784"), (pdf.GetProperty("tracking_number").GetString(), pdf.GetProperty("label_format").GetString(), pdf.GetProperty("tracking_url").GetString()));
        Assert.Equal("zpl", zpl.GetProperty("label_format").GetString());
        Assert.Equal("png", png.GetProperty("label_format").GetString());
    }

    [Fact]
    public async Task Store_ValidatesTheBody_AndTheCarrier()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });
        var dormant = await owner.CreateAsync(Carriers, new { code = "OFF", name = "Parked", driver = "local", is_active = false });

        using var empty = await owner.PostAsJsonAsync(Shipments, new { });
        using var broken = await owner.PostAsJsonAsync(Shipments, new { shipping_carrier_id = Guid.NewGuid(), delivery_note_id = Guid.NewGuid(), label_format = "gif", service_code = "no spaces!", packages_count = 0, gross_weight_kg = -1, recipient = new { name = new string('n', 151), address = string.Empty, city = new string('c', 101), postal_code = new string('p', 21), country = "ITA", phone = new string('1', 51), email = "nope" } });
        using var partial = await owner.PostAsJsonAsync(Shipments, new { shipping_carrier_id = carrier.Id(), recipient = new { name = "Mario" } });
        using var typed = await owner.PostAsJsonAsync(Shipments, new { shipping_carrier_id = 1, stock_packing_list_id = "x", delivery_note_id = "y", label_format = 2, service_code = 3, packages_count = "many", gross_weight_kg = "heavy", recipient = "Mario" });
        using var inactive = await owner.PostAsJsonAsync(Shipments, new { shipping_carrier_id = dormant.Id(), recipient = InventoryCarrierBodies.Recipient });
        using var longCode = await owner.PostAsJsonAsync(Shipments, new { shipping_carrier_id = carrier.Id(), service_code = new string('s', 51), recipient = InventoryCarrierBodies.Recipient });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(emptyErrors.TryGetProperty("shipping_carrier_id", out _));
        Assert.True(emptyErrors.TryGetProperty("recipient", out _));
        var brokenErrors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "shipping_carrier_id", "delivery_note_id", "label_format", "service_code", "packages_count", "gross_weight_kg", "recipient.name", "recipient.address", "recipient.city", "recipient.postal_code", "recipient.country", "recipient.phone", "recipient.email" })
        {
            Assert.True(brokenErrors.TryGetProperty(field, out _), field);
        }

        var partialErrors = (await partial.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "recipient.address", "recipient.city", "recipient.postal_code", "recipient.country" })
        {
            Assert.True(partialErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longCode.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheShipmentWithItsHistory_AndTheLabelInTheFormatOfTheCarrier()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var local = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own <vans>", driver = "local" });
        var ups = await owner.CreateAsync(Carriers, InventoryCarrierBodies.Ups("UPS-2"));
        var own = await BookAsync(owner, local.Id());
        var pdf = await BookAsync(owner, ups.Id());
        var zpl = await BookAsync(owner, ups.Id(), new { label_format = "zpl" });
        var png = await BookAsync(owner, ups.Id(), new { label_format = "png" });

        using var shown = await owner.GetAtAsync($"{Shipments}/{own.GetProperty("id").GetString()}");
        using var html = await owner.GetAtAsync($"{Shipments}/{own.GetProperty("id").GetString()}/label");
        using var pdfLabel = await owner.GetAtAsync($"{Shipments}/{pdf.GetProperty("id").GetString()}/label");
        using var zplLabel = await owner.GetAtAsync($"{Shipments}/{zpl.GetProperty("id").GetString()}/label");
        using var pngLabel = await owner.GetAtAsync($"{Shipments}/{png.GetProperty("id").GetString()}/label");
        using var missing = await owner.GetAtAsync($"{Shipments}/{Guid.NewGuid()}");
        using var missingLabel = await owner.GetAtAsync($"{Shipments}/{Guid.NewGuid()}/label");

        Assert.Equal(own.GetProperty("shipment_number").GetString(), (await shown.DataAsync()).GetProperty("shipment_number").GetString());
        Assert.StartsWith("text/html", html.Content.Headers.ContentType!.ToString(), StringComparison.Ordinal);
        var page = await html.Content.ReadAsStringAsync();
        Assert.Contains("Own &lt;vans&gt;", page, StringComparison.Ordinal);
        Assert.Contains(own.GetProperty("tracking_number").GetString()!, page, StringComparison.Ordinal);
        Assert.Equal("application/pdf", pdfLabel.Content.Headers.ContentType!.MediaType);
        Assert.Equal("%PDF-1.4 label", await pdfLabel.Content.ReadAsStringAsync());
        Assert.Equal("text/plain", zplLabel.Content.Headers.ContentType!.MediaType);
        Assert.Equal("^XA^FDLABEL^FS^XZ", await zplLabel.Content.ReadAsStringAsync());
        Assert.Contains(".zpl", zplLabel.Content.Headers.ContentDisposition!.ToString(), StringComparison.Ordinal);
        Assert.Equal("image/png", pngLabel.Content.Headers.ContentType!.MediaType);
        Assert.Equal("PNGDATA", await pngLabel.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingLabel.StatusCode);
    }

    [Fact]
    public async Task Tracking_RecordsStatusesByHand_AndAFinalShipmentKeepsItsStatus()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });
        var shipment = (await BookAsync(owner, carrier.Id())).GetProperty("id").GetString()!;
        var url = $"{Shipments}/{shipment}/tracking";

        using var transit = await owner.PostAsJsonAsync(url, new { status = "in_transit", occurred_at = "2026-06-15T09:00:00Z", description = "Left the depot", location = "Torino" });
        using var delivered = await owner.PostAsJsonAsync(url, new { status = "delivered", occurred_at = "2026-06-16T09:00:00Z" });
        using var late = await owner.PostAsJsonAsync(url, new { status = "failed", occurred_at = "2026-06-16T10:00:00Z" });
        using var duplicate = await owner.PostAsJsonAsync(url, new { status = "delivered", occurred_at = "2026-06-16T09:00:00Z" });
        using var now = await owner.PostAsJsonAsync(url, new { status = "returned" });

        Assert.Equal(HttpStatusCode.Created, transit.StatusCode);
        var inTransit = await transit.DataAsync();
        Assert.Equal("in_transit", inTransit.GetProperty("status").GetString());
        var events = inTransit.GetProperty("tracking_events").EnumerateArray().ToArray();
        Assert.Equal(2, events.Length);
        var manual = events.Single(e => string.Equals(e.GetProperty("status").GetString(), "in_transit", StringComparison.Ordinal));
        Assert.Equal(("Left the depot", "Torino", "manual"), (manual.GetProperty("description").GetString(), manual.GetProperty("location").GetString(), manual.GetProperty("source").GetString()));
        var done = await delivered.DataAsync();
        Assert.Equal("delivered", done.GetProperty("status").GetString());
        Assert.StartsWith("2026-06-16T09:00:00", done.GetProperty("delivered_at").GetString(), StringComparison.Ordinal);
        Assert.Equal("delivered", (await late.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(4, (await duplicate.DataAsync()).GetProperty("tracking_events").GetArrayLength());
        Assert.Equal(5, (await now.DataAsync()).GetProperty("tracking_events").GetArrayLength());
        Assert.Equal(5, await factory.TrackingEventCountAsync(Guid.Parse(shipment)));
    }

    [Fact]
    public async Task Tracking_ValidatesTheStatus_AndNeedsAShipment()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var carrier = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });
        var shipment = (await BookAsync(owner, carrier.Id())).GetProperty("id").GetString()!;
        var url = $"{Shipments}/{shipment}/tracking";

        using var empty = await owner.PostAsJsonAsync(url, new { });
        using var unknown = await owner.PostAsJsonAsync(url, new { status = "lost" });
        using var long255 = await owner.PostAsJsonAsync(url, new { status = "booked", description = new string('d', 256), location = new string('l', 151) });
        using var typed = await owner.PostAsJsonAsync(url, new { status = 1, occurred_at = "never", description = 2, location = 3 });
        using var missing = await owner.PostAsJsonAsync($"{Shipments}/{Guid.NewGuid()}/tracking", new { status = "booked" });

        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("status", out _));
        Assert.True((await unknown.ReadJsonAsync()).GetProperty("errors").TryGetProperty("status", out _));
        var longErrors = (await long255.ReadJsonAsync()).GetProperty("errors");
        Assert.True(longErrors.TryGetProperty("description", out _));
        Assert.True(longErrors.TryGetProperty("location", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Refresh_StoresTheNewsOfTheCarrier_AndHasNoneFromALocalOne()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var local = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });
        var ups = await owner.CreateAsync(Carriers, InventoryCarrierBodies.Ups("UPS-3"));
        var own = (await BookAsync(owner, local.Id())).GetProperty("id").GetString()!;
        var real = (await BookAsync(owner, ups.Id())).GetProperty("id").GetString()!;
        var cancelled = (await BookAsync(owner, ups.Id())).GetProperty("id").GetString()!;
        using var cancel = await owner.PostAsync($"{Shipments}/{cancelled}/cancel", content: null);

        using var localRefresh = await owner.PostAsync($"{Shipments}/{own}/refresh", content: null);
        using var first = await owner.PostAsync($"{Shipments}/{real}/refresh", content: null);
        using var second = await owner.PostAsync($"{Shipments}/{real}/refresh", content: null);
        using var skipped = await owner.PostAsync($"{Shipments}/{cancelled}/refresh", content: null);
        using var missing = await owner.PostAsync($"{Shipments}/{Guid.NewGuid()}/refresh", content: null);

        Assert.Equal(1, (await localRefresh.DataAsync()).GetProperty("tracking_events").GetArrayLength());
        var news = await first.DataAsync();
        Assert.Equal("in_transit", news.GetProperty("status").GetString());
        var carrierEvent = news.GetProperty("tracking_events").EnumerateArray().Last();
        Assert.Equal(("Left the hub", "Milano", "carrier"), (carrierEvent.GetProperty("description").GetString(), carrierEvent.GetProperty("location").GetString(), carrierEvent.GetProperty("source").GetString()));
        Assert.Equal(2, (await second.DataAsync()).GetProperty("tracking_events").GetArrayLength());
        Assert.Equal("cancelled", (await skipped.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(2, (await skipped.DataAsync()).GetProperty("tracking_events").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Cancel_VoidsTheShipmentWithTheCarrier_OrInTheApplicationOnly()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var local = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });
        var ups = await owner.CreateAsync(Carriers, InventoryCarrierBodies.Ups("UPS-4"));
        var own = (await BookAsync(owner, local.Id())).GetProperty("id").GetString()!;
        var real = (await BookAsync(owner, ups.Id())).GetProperty("id").GetString()!;

        using var inApp = await owner.PostAsync($"{Shipments}/{own}/cancel", content: null);
        using var withCarrier = await owner.PostAsync($"{Shipments}/{real}/cancel", content: null);
        using var twice = await owner.PostAsync($"{Shipments}/{own}/cancel", content: null);
        using var missing = await owner.PostAsync($"{Shipments}/{Guid.NewGuid()}/cancel", content: null);

        var local200 = await inApp.DataAsync();
        Assert.False(local200.GetProperty("carrier_notified").GetBoolean());
        Assert.Equal("cancelled", local200.GetProperty("shipment").GetProperty("status").GetString());
        var cancelledEvent = local200.GetProperty("shipment").GetProperty("tracking_events").EnumerateArray().Last();
        Assert.Equal(("cancelled", "system", "Cancelled in the application, the carrier was not notified"), (cancelledEvent.GetProperty("status").GetString(), cancelledEvent.GetProperty("source").GetString(), cancelledEvent.GetProperty("description").GetString()));
        var real200 = await withCarrier.DataAsync();
        Assert.True(real200.GetProperty("carrier_notified").GetBoolean());
        Assert.Equal("carrier", real200.GetProperty("shipment").GetProperty("tracking_events").EnumerateArray().Last().GetProperty("source").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Cancel_RefusesDeliveredAndReturnedShipments_AndPickedUpOnesOfACarrierWithoutCancellation()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var local = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });
        var delivered = (await BookAsync(owner, local.Id())).GetProperty("id").GetString()!;
        var returned = (await BookAsync(owner, local.Id())).GetProperty("id").GetString()!;
        var pickedUp = (await BookAsync(owner, local.Id())).GetProperty("id").GetString()!;
        foreach (var (id, status) in new[] { (delivered, "delivered"), (returned, "returned"), (pickedUp, "picked_up") })
        {
            using var moved = await owner.PostAsJsonAsync($"{Shipments}/{id}/tracking", new { status });
            Assert.Equal(HttpStatusCode.Created, moved.StatusCode);
        }

        using var afterDelivery = await owner.PostAsync($"{Shipments}/{delivered}/cancel", content: null);
        using var afterReturn = await owner.PostAsync($"{Shipments}/{returned}/cancel", content: null);
        using var afterPickUp = await owner.PostAsync($"{Shipments}/{pickedUp}/cancel", content: null);

        foreach (var refused in new[] { afterDelivery, afterReturn, afterPickUp })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        }

        Assert.Contains("delivered", await afterDelivery.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("OWN", await afterPickUp.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Shipments_AreLimitedToTheTenantAndTheModule_AndWritesNeedTheWriteAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("Ship");
        var foreign = await factory.SeedInventoryWorldAsync("ShipForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var outsider = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var carrier = await owner.CreateAsync(Carriers, new { code = "OWN", name = "Own vans", driver = "local" });
        var shipment = (await BookAsync(owner, carrier.Id())).GetProperty("id").GetString()!;

        using var readerShow = await reader.GetAtAsync($"{Shipments}/{shipment}");
        using var readerBook = await reader.PostAsJsonAsync(Shipments, new { shipping_carrier_id = carrier.Id(), recipient = InventoryCarrierBodies.Recipient });
        using var readerCancel = await reader.PostAsync($"{Shipments}/{shipment}/cancel", content: null);
        using var deniedShow = await denied.GetAtAsync($"{Shipments}/{shipment}");
        using var outsiderShow = await outsider.GetAtAsync($"{Shipments}/{shipment}");
        using var outsiderBook = await outsider.PostAsJsonAsync(Shipments, new { shipping_carrier_id = carrier.Id(), recipient = InventoryCarrierBodies.Recipient });

        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerBook.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCancel.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, outsiderShow.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outsiderBook.StatusCode);
    }

    private static decimal Number(JsonElement value) => value.ValueKind == JsonValueKind.String ? decimal.Parse(value.GetString()!, System.Globalization.CultureInfo.InvariantCulture) : value.GetDecimal();

    private static async Task<JsonElement> BookAsync(HttpClient client, string carrier, object? extra = null)
    {
        var body = new Dictionary<string, object?> { ["shipping_carrier_id"] = carrier, ["recipient"] = InventoryCarrierBodies.Recipient };
        if (extra is not null)
        {
            foreach (var property in extra.GetType().GetProperties())
            {
                body[property.Name] = property.GetValue(extra);
            }
        }

        using var response = await client.PostAsJsonAsync(Shipments, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.DataAsync();
    }
}
