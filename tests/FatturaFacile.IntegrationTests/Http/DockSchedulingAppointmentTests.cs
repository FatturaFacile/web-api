// <copyright file="DockSchedulingAppointmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DockSchedulingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DockSchedulingAppointmentTests(DockSchedulingFactory factory) : IClassFixture<DockSchedulingFactory>
{
    [Fact]
    public async Task Docks_CanBeManagedOnlyByTheManagers()
    {
        var world = await factory.SeedDockWorldAsync("Docks");
        using var owner = await factory.CreateBearerClientAsync(world.Owner);
        using var operatorClient = await factory.CreateBearerClientAsync(world.Operator);

        var dock = await owner.CreateDockAsync(world.WarehouseId, "D1");
        var path = $"{Root}/docks/{dock.Id()}";
        Assert.Equal("dock_code_taken", await owner.RefusalAsync(HttpMethod.Post, Root + "/docks", HttpStatusCode.UnprocessableEntity, new { warehouse_id = world.WarehouseId, code = "D1", name = "Again", dock_type = "van_bay" }));
        _ = await operatorClient.RefusalAsync(HttpMethod.Put, path, HttpStatusCode.Forbidden, new { name = "No" });
        var changed = await owner.SendOkAsync(HttpMethod.Put, path, new { name = "Ramp one", required_equipment = new[] { "forklift" }, is_active = true });
        Assert.Equal("Ramp one", changed.GetProperty("name").GetString());
        var read = await operatorClient.SendOkAsync(HttpMethod.Get, path);
        Assert.Equal("Ramp one", read.GetProperty("name").GetString());
        Assert.Equal("forklift", read.GetProperty("required_equipment")[0].GetString());
        Assert.Equal(1, (await owner.SendOkAsync(HttpMethod.Get, $"{Root}/docks?warehouse_id={world.WarehouseId}&is_active=1")).GetArrayLength());
        var estimate = await owner.SendOkAsync(HttpMethod.Get, $"{Root}/slot-estimate?loading_dock_id={dock.Id()}&pallet_count=10&parcel_count=4");
        Assert.Equal(45, estimate.GetProperty("duration_minutes").GetInt32());
        _ = await owner.SendOkAsync(HttpMethod.Delete, path);
        Assert.Equal("dock_not_found", await owner.RefusalAsync(HttpMethod.Get, path, HttpStatusCode.NotFound));
    }

    [Fact]
    public async Task LookupsAndSettings_ExposeTheDefaultsAndTheChanges()
    {
        var world = await factory.SeedDockWorldAsync("Settings");
        using var owner = await factory.CreateBearerClientAsync(world.Owner);

        var lookups = await owner.SendOkAsync(HttpMethod.Get, Root + "/lookups");
        Assert.Equal(90, lookups.GetProperty("grace_period_minutes").GetInt32());
        Assert.Equal(60, lookups.GetProperty("thresholds").GetProperty("warning").GetInt32());
        var saved = await owner.SendOkAsync(HttpMethod.Put, Root + "/settings", new { grace_period_minutes = 120 });
        Assert.Equal(120, saved.GetProperty("grace_period_minutes").GetInt32());
        saved = await owner.SendOkAsync(HttpMethod.Put, Root + "/settings", new { booking_link_ttl_hours = 24 });
        Assert.Equal(120, saved.GetProperty("grace_period_minutes").GetInt32());
        _ = await owner.RefusalAsync(HttpMethod.Put, Root + "/settings", HttpStatusCode.UnprocessableEntity, new { grace_period_minutes = 5 });
        Assert.Equal(24, (await owner.SendOkAsync(HttpMethod.Get, Root + "/settings")).GetProperty("booking_link_ttl_hours").GetInt32());
    }

    [Fact]
    public async Task Appointments_AreBookedChangedRescheduledAndCancelled()
    {
        var world = await factory.SeedDockWorldAsync("Appointments");
        using var owner = await factory.CreateBearerClientAsync(world.Owner);
        var dock = (await owner.CreateDockAsync(world.WarehouseId, "D1")).Id();
        var day = WorkingDay();

        var booking = await owner.BookAsync(dock, day.At());
        var path = $"{Root}/appointments/{booking.Id()}";
        Assert.Equal("confirmed", booking.GetProperty("status").GetString());
        Assert.StartsWith("/public/dock-booking/", booking.GetProperty("booking_link").GetProperty("path").GetString(), StringComparison.Ordinal);
        Assert.Equal("slot_unavailable", await owner.RefusalAsync(HttpMethod.Post, Root + "/appointments", HttpStatusCode.Conflict, new { loading_dock_id = dock, scheduled_start_at = day.At(), reference_type = "manual", pallet_count = 1 }));
        Assert.Equal("outside_operating_hours", await owner.RefusalAsync(HttpMethod.Post, Root + "/appointments", HttpStatusCode.UnprocessableEntity, new { loading_dock_id = dock, scheduled_start_at = day.At(1), reference_type = "manual", pallet_count = 1 }));
        Assert.Equal("dock_required", await owner.RefusalAsync(HttpMethod.Post, Root + "/appointments", HttpStatusCode.UnprocessableEntity, new { warehouse_id = world.WarehouseId, scheduled_start_at = day.At(), reference_type = "manual", pallet_count = 1 }));
        Assert.Equal("dock_warehouse_required", await owner.RefusalAsync(HttpMethod.Post, Root + "/appointments", HttpStatusCode.UnprocessableEntity, new { reference_type = "manual", pallet_count = 1 }));
        Assert.Equal("dock_incompatible", await owner.RefusalAsync(HttpMethod.Post, Root + "/appointments", HttpStatusCode.UnprocessableEntity, new { loading_dock_id = dock, scheduled_start_at = day.At(12), reference_type = "manual", pallet_count = 1, requires_cold_chain = true }));

        var updated = await owner.SendOkAsync(HttpMethod.Put, path, new { pallet_count = 30, cargo_notes = "Fragile", trailer_plate = (string?)null });
        Assert.Equal("Fragile", updated.GetProperty("cargo_notes").GetString());
        Assert.Equal("Rossi Trasporti", updated.GetProperty("carrier_company_name").GetString());
        Assert.Equal(75, updated.GetProperty("calculated_duration_minutes").GetInt32());
        var moved = await owner.SendOkAsync(HttpMethod.Post, path + "/reschedule", new { scheduled_start_at = day.At(12) });
        Assert.Equal(day.At(12), moved.GetProperty("scheduled_start_at").GetDateTime().ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture));
        _ = await owner.SendOkAsync(HttpMethod.Post, path + "/booking-link?send=1");

        var availability = await owner.SendOkAsync(HttpMethod.Get, $"{Root}/availability?date={day:yyyy-MM-dd}&warehouse_id={world.WarehouseId}&pallet_count=5");
        Assert.Equal(1, availability.GetProperty("docks")[0].GetProperty("bookings").GetArrayLength());
        Assert.NotEqual(0, availability.GetProperty("docks")[0].GetProperty("slots").GetArrayLength());
        _ = await owner.RefusalAsync(HttpMethod.Get, Root + "/availability", HttpStatusCode.UnprocessableEntity);

        _ = await owner.RefusalAsync(HttpMethod.Get, $"{Root}/appointments?status=gone&per_page=500", HttpStatusCode.UnprocessableEntity);
        _ = await owner.RefusalAsync(HttpMethod.Get, $"{Root}/slot-estimate?pallet_count=-1", HttpStatusCode.UnprocessableEntity);

        var listed = await owner.SendOkAsync(HttpMethod.Get, $"{Root}/appointments?search=rossi&status=confirmed&date_from={day:yyyy-MM-dd}&date_to={day:yyyy-MM-dd}&loading_dock_id={dock}");
        Assert.Equal(1, listed.GetArrayLength());
        var cancelled = await owner.SendOkAsync(HttpMethod.Post, path + "/cancel", new { reason = "Customer request" });
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal("dock_cannot_cancel", await owner.RefusalAsync(HttpMethod.Post, path + "/cancel", HttpStatusCode.Conflict));
        Assert.Equal("appointment_locked", await owner.RefusalAsync(HttpMethod.Put, path, HttpStatusCode.Conflict, new { pallet_count = 1 }));
        Assert.Equal("cancelled", (await owner.SendOkAsync(HttpMethod.Get, path)).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Appointments_AreIsolatedByTenantAndReadOnlyForReaders()
    {
        var world = await factory.SeedDockWorldAsync("Isolation");
        using var owner = await factory.CreateBearerClientAsync(world.Owner);
        using var reader = await factory.CreateBearerClientAsync(world.Reader);
        using var foreign = await factory.CreateBearerClientAsync(world.Foreign);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var dock = (await owner.CreateDockAsync(world.WarehouseId, "D1")).Id();
        var path = $"{Root}/appointments/{(await owner.BookAsync(dock, start: null)).Id()}";

        Assert.Equal("booking_not_found", await foreign.RefusalAsync(HttpMethod.Get, path, HttpStatusCode.NotFound));
        Assert.Equal(0, (await foreign.SendOkAsync(HttpMethod.Get, Root + "/appointments")).GetArrayLength());
        Assert.Equal("pending_carrier", (await reader.SendOkAsync(HttpMethod.Get, path)).GetProperty("status").GetString());
        _ = await reader.RefusalAsync(HttpMethod.Post, path + "/cancel", HttpStatusCode.Forbidden, new { });
        using var response = await anonymous.GetAtAsync(Root + "/appointments");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PurchaseOrderAppointments_RefuseAnUnknownOrder()
    {
        var world = await factory.SeedDockWorldAsync("Order");
        using var owner = await factory.CreateBearerClientAsync(world.Owner);

        var code = await owner.RefusalAsync(HttpMethod.Post, $"{Root}/purchase-orders/{Guid.CreateVersion7()}/appointment", HttpStatusCode.NotFound, new { warehouse_id = world.WarehouseId, pallet_count = 2 });

        Assert.Equal("purchase_order_not_found", code);
    }
}
