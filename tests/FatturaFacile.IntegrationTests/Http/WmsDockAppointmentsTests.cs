// <copyright file="WmsDockAppointmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The dock appointments of the WMS module: booking with its rules, listing and filtering, change, deletion, the life of a booking,
/// validation, access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsDockAppointmentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Appointments = "/api/v1/wms/dock-appointments";
    private const string Doors = "/api/v1/wms/dock-doors";

    [Fact]
    public async Task Store_BooksASlot_OnTheDoorOfItsWarehouse()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "North");
        var door = await CreateDoorAsync(client, warehouse, "D1", "both");
        var start = Slot(1, 8);

        using var plain = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Fast Freight", direction = "inbound", starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });
        var item = await factory.AddStockItemAsync(world.Tenant, "DA-ITEM");
        using var order = await client.PostAsJsonAsync("/api/v1/wms/cross-dock-orders", new { warehouse_id = warehouse, inbound_reference = "PO-77", outbound_reference = "SO-77", lines = new[] { new { stock_item_id = item, inbound_quantity = 1 } } });
        var crossDock = (await order.ReportDataAsync()).GetProperty("id").GetString();
        using var full = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Slow Freight", reference = "PO-77", direction = "outbound", starts_at = Iso(start.AddHours(2)), ends_at = Iso(start.AddHours(3)), cross_dock_order_id = crossDock, notes = "Pallets" });
        using var adjacent = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Next", direction = "inbound", starts_at = Iso(start.AddHours(1)), ends_at = Iso(start.AddHours(2)) });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal((door.ToString(), warehouse.ToString(), "Fast Freight", "inbound", "scheduled"), (created.GetProperty("dock_door_id").GetString(), created.GetProperty("warehouse_id").GetString(), created.GetProperty("carrier_name").GetString(), created.GetProperty("direction").GetString(), created.GetProperty("status").GetString()));
        Assert.Equal(JsonValueKind.Null, created.GetProperty("reference").ValueKind);
        Assert.Equal(JsonValueKind.Null, created.GetProperty("checked_in_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, created.GetProperty("completed_at").ValueKind);
        Assert.Equal(("D1", door.ToString()), (created.GetProperty("door").GetProperty("code").GetString(), created.GetProperty("door").GetProperty("id").GetString()));
        Assert.Equal(start, created.GetProperty("starts_at").GetDateTime().ToUniversalTime());
        Assert.Equal(HttpStatusCode.Created, full.StatusCode);
        var detailed = await full.ReportDataAsync();
        Assert.Equal(("PO-77", "outbound", "Pallets"), (detailed.GetProperty("reference").GetString(), detailed.GetProperty("direction").GetString(), detailed.GetProperty("notes").GetString()));
        Assert.Equal(JsonValueKind.String, detailed.GetProperty("cross_dock_order_id").ValueKind);
        Assert.Equal(HttpStatusCode.Created, adjacent.StatusCode);
    }

    [Fact]
    public async Task Store_RefusesASlotTheDoorCannotTake()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var door = await CreateDoorAsync(client, warehouse, "D1", "inbound");
        var closed = await CreateDoorAsync(client, warehouse, "D2", "both", isActive: false);
        var start = Slot(1, 8);
        var first = await BookAsync(client, door, start, start.AddHours(2));
        var cancelled = await BookAsync(client, door, start.AddHours(3), start.AddHours(4));
        using var cancel = await client.PostAsync($"{Appointments}/{cancelled}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);

        using var overlapping = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Late", direction = "inbound", starts_at = Iso(start.AddHours(1)), ends_at = Iso(start.AddHours(3)) });
        using var inside = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Inside", direction = "inbound", starts_at = Iso(start.AddMinutes(30)), ends_at = Iso(start.AddMinutes(45)) });
        using var reusesCancelled = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Free again", direction = "inbound", starts_at = Iso(start.AddHours(3)), ends_at = Iso(start.AddHours(4)) });
        using var wrongDirection = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Out", direction = "outbound", starts_at = Iso(start.AddHours(10)), ends_at = Iso(start.AddHours(11)) });
        using var inactive = await client.PostAsJsonAsync(Appointments, new { dock_door_id = closed, carrier_name = "Closed", direction = "inbound", starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });
        using var backwards = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Back", direction = "inbound", starts_at = Iso(start.AddHours(6)), ends_at = Iso(start.AddHours(5)) });
        using var empty = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "Zero", direction = "inbound", starts_at = Iso(start.AddHours(6)), ends_at = Iso(start.AddHours(6)) });

        Assert.NotEqual(Guid.Empty, first);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlapping.StatusCode);
        (await overlapping.ReadJsonAsync()).AssertErrors("starts_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inside.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reusesCancelled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongDirection.StatusCode);
        (await wrongDirection.ReadJsonAsync()).AssertErrors("direction");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        (await inactive.ReadJsonAsync()).AssertErrors("dock_door_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        (await backwards.ReadJsonAsync()).AssertErrors("ends_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("ends_at");
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaInvalid");
        var other = await factory.SeedInvoicingWorldAsync("DaInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var door = await CreateDoorAsync(client, warehouse, "D1", "both");
        var foreignDoor = await CreateDoorAsync(foreignClient, foreignWarehouse, "F1", "both");
        var start = Slot(1, 8);

        using var empty = await client.PostAsJsonAsync(Appointments, new { });
        using var invalid = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = new string('c', 161), reference = new string('r', 101), direction = "both", starts_at = Iso(start), ends_at = Iso(start.AddHours(1)), notes = new string('n', 5001) });
        using var typed = await client.PostAsJsonAsync(Appointments, new { dock_door_id = "nope", carrier_name = 5, direction = 4, starts_at = "soon", ends_at = "later", cross_dock_order_id = "x" });
        using var nulls = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = (string?)null, direction = (string?)null, starts_at = (string?)null, ends_at = (string?)null });
        using var unknown = await client.PostAsJsonAsync(Appointments, new { dock_door_id = Guid.NewGuid(), carrier_name = "X", direction = "inbound", starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });
        using var foreign = await client.PostAsJsonAsync(Appointments, new { dock_door_id = foreignDoor, carrier_name = "X", direction = "inbound", starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("dock_door_id", "carrier_name", "direction", "starts_at", "ends_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("carrier_name", "reference", "direction", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("dock_door_id", "carrier_name", "direction", "starts_at", "ends_at", "cross_dock_order_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("carrier_name", "direction", "starts_at", "ends_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("dock_door_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("dock_door_id");
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheAppointments_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        var northDoor = await CreateDoorAsync(client, north, "N1", "both");
        var southDoor = await CreateDoorAsync(client, south, "S1", "both");
        var day = Slot(10, 0);
        _ = await BookAsync(client, northDoor, day.AddHours(8), day.AddHours(9), "Alpha Cargo", "REF-A", "inbound");
        var second = await BookAsync(client, northDoor, day.AddHours(10), day.AddHours(11), "Beta Cargo", "REF-B", "outbound");
        _ = await BookAsync(client, southDoor, day.AddDays(2).AddHours(8), day.AddDays(2).AddHours(9), "Gamma Cargo", "REF-G", "inbound");
        using var cancel = await client.PostAsync($"{Appointments}/{second}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        var dayText = Day(day);

        var all = await CarriersAsync(client, string.Empty);
        var byWarehouse = await CarriersAsync(client, $"?warehouse_id={south}");
        var byDoor = await CarriersAsync(client, $"?dock_door_id={northDoor}");
        var byDirection = await CarriersAsync(client, "?direction=outbound");
        var byStatus = await CarriersAsync(client, "?status=cancelled");
        var from = await CarriersAsync(client, $"?from={Day(day.AddDays(1))}");
        var to = await CarriersAsync(client, $"?to={dayText}");
        var window = await CarriersAsync(client, $"?from={dayText}&to={dayText}");
        var byCarrier = await CarriersAsync(client, "?search=GAMMA");
        var byReference = await CarriersAsync(client, "?search=ref-b");
        var sorted = await CarriersAsync(client, "?sort_by=carrier_name&sort_dir=desc");
        using var paged = await client.GetAtAsync(Appointments + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Appointments + "?grid_values=status");
        using var invalid = await client.GetAtAsync(Appointments + "?warehouse_id=x&dock_door_id=y&direction=both&status=lost&from=1/2/2026&to=soon&search=" + new string('s', 101));

        Assert.Equal(["Alpha Cargo", "Beta Cargo", "Gamma Cargo"], all);
        Assert.Equal(["Gamma Cargo"], byWarehouse);
        Assert.Equal(["Alpha Cargo", "Beta Cargo"], byDoor);
        Assert.Equal(["Beta Cargo"], byDirection);
        Assert.Equal(["Beta Cargo"], byStatus);
        Assert.Equal(["Gamma Cargo"], from);
        Assert.Equal(["Alpha Cargo", "Beta Cargo"], to);
        Assert.Equal(["Alpha Cargo", "Beta Cargo"], window);
        Assert.Equal(["Gamma Cargo"], byCarrier);
        Assert.Equal(["Beta Cargo"], byReference);
        Assert.Equal(["Gamma Cargo", "Beta Cargo", "Alpha Cargo"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("Beta Cargo", 3), (page.GetProperty("data")[0].GetProperty("carrier_name").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "dock_door_id", "direction", "status", "from", "to", "search");
    }

    [Fact]
    public async Task Update_ChangesOnlyWhatIsSent_AndOnlyWhileScheduled()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var door = await CreateDoorAsync(client, warehouse, "D1", "both");
        var start = Slot(2, 8);
        var id = await BookAsync(client, door, start, start.AddHours(1), "Original", "REF-1", "inbound");
        var neighbour = await BookAsync(client, door, start.AddHours(3), start.AddHours(4), "Neighbour");

        using var changed = await client.PutAsJsonAsync($"{Appointments}/{id}", new { carrier_name = "Changed", reference = "REF-2", direction = "outbound", starts_at = Iso(start.AddMinutes(30)), ends_at = Iso(start.AddMinutes(90)), notes = "Moved", dock_door_id = Guid.NewGuid() });
        using var sameSlot = await client.PutAsJsonAsync($"{Appointments}/{id}", new { starts_at = Iso(start.AddMinutes(30)) });
        using var cleared = await client.PutAsJsonAsync($"{Appointments}/{id}", new { reference = (string?)null, notes = (string?)null, cross_dock_order_id = (Guid?)null });
        using var untouched = await client.PutAsJsonAsync($"{Appointments}/{id}", new { });
        using var clash = await client.PutAsJsonAsync($"{Appointments}/{id}", new { ends_at = Iso(start.AddHours(4)) });
        using var backwards = await client.PutAsJsonAsync($"{Appointments}/{id}", new { ends_at = Iso(start) });
        using var inverted = await client.PutAsJsonAsync($"{Appointments}/{id}", new { starts_at = Iso(start.AddHours(2)), ends_at = Iso(start.AddHours(1)) });
        using var invalid = await client.PutAsJsonAsync($"{Appointments}/{id}", new { carrier_name = (string?)null, direction = "both", reference = new string('r', 101) });
        using var unknown = await client.PutAsJsonAsync($"{Appointments}/{Guid.NewGuid()}", new { carrier_name = "Z" });
        using var checkIn = await client.PostAsync($"{Appointments}/{neighbour}/check-in", null);
        using var checkedIn = await client.PutAsJsonAsync($"{Appointments}/{neighbour}", new { carrier_name = "Too late" });

        var data = await changed.ReportDataAsync();
        Assert.Equal(("Changed", "REF-2", "outbound", "Moved", door.ToString()), (data.GetProperty("carrier_name").GetString(), data.GetProperty("reference").GetString(), data.GetProperty("direction").GetString(), data.GetProperty("notes").GetString(), data.GetProperty("dock_door_id").GetString()));
        Assert.Equal(start.AddMinutes(30), data.GetProperty("starts_at").GetDateTime().ToUniversalTime());
        Assert.Equal(HttpStatusCode.OK, sameSlot.StatusCode);
        var blank = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, "Changed"), (blank.GetProperty("reference").ValueKind, blank.GetProperty("notes").ValueKind, blank.GetProperty("cross_dock_order_id").ValueKind, blank.GetProperty("carrier_name").GetString()));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        (await clash.ReadJsonAsync()).AssertErrors("starts_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        (await backwards.ReadJsonAsync()).AssertErrors("ends_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inverted.StatusCode);
        (await inverted.ReadJsonAsync()).AssertErrors("ends_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("carrier_name", "direction", "reference");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, checkIn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, checkedIn.StatusCode);
        (await checkedIn.ReadJsonAsync()).AssertErrors("status");
    }

    [Fact]
    public async Task Update_RefusesABookingOfADoorThatWasClosed()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaDoorChange");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var door = await CreateDoorAsync(client, warehouse, "D1", "both");
        var start = Slot(2, 8);
        var id = await BookAsync(client, door, start, start.AddHours(1), "Carrier", direction: "inbound");
        using var close = await client.PutAsJsonAsync($"{Doors}/{door}", new { is_active = false });

        using var update = await client.PutAsJsonAsync($"{Appointments}/{id}", new { notes = "Closed door" });

        Assert.Equal(HttpStatusCode.OK, close.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, update.StatusCode);
        (await update.ReadJsonAsync()).AssertErrors("dock_door_id");
    }

    [Fact]
    public async Task Actions_MoveABookingAlongItsLife()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaActions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var door = await CreateDoorAsync(client, warehouse, "D1", "both");
        var past = DateTime.UtcNow.AddHours(-3);
        var future = Slot(3, 8);
        var flow = await BookAsync(client, door, past, past.AddHours(1));
        var missed = await BookAsync(client, door, past.AddHours(2), past.AddHours(2.5));
        var upcoming = await BookAsync(client, door, future, future.AddHours(1));
        var withdrawn = await BookAsync(client, door, future.AddHours(2), future.AddHours(3));

        using var early = await client.PostAsync($"{Appointments}/{flow}/complete", null);
        using var checkedIn = await client.PostAsync($"{Appointments}/{flow}/check-in", null);
        using var again = await client.PostAsync($"{Appointments}/{flow}/check-in", null);
        using var cancelCheckedIn = await client.PostAsync($"{Appointments}/{flow}/cancel", null);
        using var noShowCheckedIn = await client.PostAsync($"{Appointments}/{flow}/no-show", null);
        using var completed = await client.PostAsync($"{Appointments}/{flow}/complete", null);
        using var reopened = await client.PostAsync($"{Appointments}/{flow}/check-in", null);
        using var notShown = await client.PostAsync($"{Appointments}/{missed}/no-show", null);
        using var notShownAgain = await client.PostAsync($"{Appointments}/{missed}/no-show", null);
        using var tooEarly = await client.PostAsync($"{Appointments}/{upcoming}/no-show", null);
        using var cancelled = await client.PostAsync($"{Appointments}/{withdrawn}/cancel", null);
        using var cancelledAgain = await client.PostAsync($"{Appointments}/{withdrawn}/cancel", null);
        using var unknownCheckIn = await client.PostAsync($"{Appointments}/{Guid.NewGuid()}/check-in", null);
        using var unknownNoShow = await client.PostAsync($"{Appointments}/{Guid.NewGuid()}/no-show", null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        (await early.ReadJsonAsync()).AssertErrors("status");
        var arrived = await checkedIn.ReportDataAsync();
        Assert.Equal("checked_in", arrived.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, arrived.GetProperty("checked_in_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelCheckedIn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noShowCheckedIn.StatusCode);
        var done = await completed.ReportDataAsync();
        Assert.Equal("completed", done.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, done.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reopened.StatusCode);
        Assert.Equal("no_show", (await notShown.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notShownAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        (await tooEarly.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelledAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownCheckIn.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownNoShow.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveABooking_UnlessTheCarrierCameIn()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var door = await CreateDoorAsync(client, warehouse, "D1", "both");
        var start = Slot(4, 8);
        var id = await BookAsync(client, door, start, start.AddHours(1), "Shown");
        var arrived = await BookAsync(client, door, start.AddHours(2), start.AddHours(3));
        var done = await BookAsync(client, door, start.AddHours(4), start.AddHours(5));
        var withdrawn = await BookAsync(client, door, start.AddHours(6), start.AddHours(7));
        using var checkIn = await client.PostAsync($"{Appointments}/{arrived}/check-in", null);
        using var checkInDone = await client.PostAsync($"{Appointments}/{done}/check-in", null);
        using var complete = await client.PostAsync($"{Appointments}/{done}/complete", null);
        using var cancel = await client.PostAsync($"{Appointments}/{withdrawn}/cancel", null);

        using var shown = await client.GetAtAsync($"{Appointments}/{id}");
        using var deletedCheckedIn = await client.DeleteAtAsync($"{Appointments}/{arrived}");
        using var deletedCompleted = await client.DeleteAtAsync($"{Appointments}/{done}");
        using var deletedCancelled = await client.DeleteAtAsync($"{Appointments}/{withdrawn}");
        using var deleted = await client.DeleteAtAsync($"{Appointments}/{id}");
        using var again = await client.DeleteAtAsync($"{Appointments}/{id}");
        using var gone = await client.GetAtAsync($"{Appointments}/{id}");

        Assert.Equal("Shown", (await shown.ReportDataAsync()).GetProperty("carrier_name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, deletedCheckedIn.StatusCode);
        (await deletedCheckedIn.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, deletedCompleted.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deletedCancelled.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.OK, checkIn.StatusCode);
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
    }

    [Fact]
    public async Task Appointments_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("DaAccess");
        var other = await factory.SeedInvoicingWorldAsync("DaAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "DaDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var door = await CreateDoorAsync(client, warehouse, "D1", "both");
        var start = Slot(5, 8);
        var id = await BookAsync(client, door, start, start.AddHours(1));

        using var crossShow = await foreign.GetAtAsync($"{Appointments}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Appointments}/{id}", new { carrier_name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Appointments}/{id}");
        using var crossCheckIn = await foreign.PostAsync($"{Appointments}/{id}/check-in", null);
        using var crossList = await foreign.GetAtAsync(Appointments);
        using var deniedList = await denied.GetAtAsync(Appointments);
        using var readerList = await reader.GetAtAsync(Appointments);
        using var readerShow = await reader.GetAtAsync($"{Appointments}/{id}");
        using var readerStore = await reader.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = "R", direction = "inbound", starts_at = Iso(start.AddHours(5)), ends_at = Iso(start.AddHours(6)) });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Appointments}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Appointments}/{id}");
        using var readerCheckIn = await reader.PostAsync($"{Appointments}/{id}/check-in", null);
        using var anonymousList = await anonymous.GetAtAsync(Appointments);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossCheckIn.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCheckIn.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static DateTime Slot(int daysAhead, int hour) =>
        DateTime.SpecifyKind(DateTime.UtcNow.Date.AddDays(daysAhead).AddHours(hour), DateTimeKind.Utc);

    private static string Day(DateTime value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Iso(DateTime value) => value.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    private static async Task<Guid> CreateDoorAsync(HttpClient client, Guid warehouse, string code, string direction, bool isActive = true)
    {
        using var response = await client.PostAsJsonAsync(Doors, new { warehouse_id = warehouse, code, direction, is_active = isActive });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<Guid> BookAsync(HttpClient client, Guid door, DateTime start, DateTime end, string carrier = "Carrier", string? reference = null, string direction = "inbound")
    {
        using var response = await client.PostAsJsonAsync(Appointments, new { dock_door_id = door, carrier_name = carrier, reference, direction, starts_at = Iso(start), ends_at = Iso(end) });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CarriersAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Appointments + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(d => d.GetProperty("carrier_name").GetString()!)];
    }
}
