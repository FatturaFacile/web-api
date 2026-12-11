// <copyright file="InventoryRepairOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryRepairOrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/repair-orders";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Open_CopiesTheCustomerThePurchaseAndTheWarranty_AndPutsTheSerialInRepair()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { stock_serial_number_id = serial, fault_description = "Does not start" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Matches("^REP-[0-9]{8}-[0-9A-F]{6}$", data.GetProperty("repair_number").GetString());
        Assert.Equal("received", data.GetProperty("status").GetString());
        Assert.Equal(customer.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal(serial.ToString(), data.GetProperty("stock_serial_number_id").GetString());
        Assert.Equal(stock.ItemA.ToString(), data.GetProperty("stock_item_id").GetString());
        Assert.True(data.GetProperty("is_under_warranty").GetBoolean());
        Assert.Equal(120m, data.GetProperty("purchase_value").GetDecimal());
        Assert.Equal("CHF", data.GetProperty("purchase_currency").GetString());
        Assert.Equal(0m, data.GetProperty("labour_amount").GetDecimal());
        Assert.Equal(0m, data.GetProperty("parts_amount").GetDecimal());
        Assert.Equal("Does not start", data.GetProperty("fault_description").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("delivered_at").ValueKind);
        Assert.Equal("in_repair", await factory.SerialStatusAsync(serial));
    }

    [Fact]
    public async Task Open_UsesTheGivenCustomer_AndIsOutOfWarrantyWhenItExpiredOrNeverStarted()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var named = await factory.AddContactAsync(world.Tenant, "Other Customer SA");
        var expired = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-400), Today.AddDays(-35));
        var later = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(10), Today.AddDays(400));
        var bare = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.PostAsJsonAsync(Root, new { stock_serial_number_id = expired, fault_description = "Cracked" });
        using var second = await owner.PostAsJsonAsync(Root, new { stock_serial_number_id = later, fault_description = "Cracked" });
        using var third = await owner.PostAsJsonAsync(Root, new { stock_serial_number_id = bare, contact_id = named, fault_description = "Cracked" });

        foreach (var response in new[] { first, second, third })
        {
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.False((await response.ReadJsonAsync()).GetProperty("data").GetProperty("is_under_warranty").GetBoolean());
        }

        var data = (await third.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(named.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("purchase_value").ValueKind);
    }

    [Fact]
    public async Task Open_NeedsACustomer()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var bare = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { stock_serial_number_id = bare, fault_description = "Cracked" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("inventory_repair_no_customer", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("in_stock", await factory.SerialStatusAsync(bare));
    }

    [Fact]
    public async Task Open_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { stock_serial_number_id = Guid.NewGuid(), contact_id = Guid.NewGuid(), fault_description = new string('x', 5001) });
        using var typed = await owner.PostAsJsonAsync(Root, new { stock_serial_number_id = "nope", contact_id = 4, fault_description = 5 });

        foreach (var response in new[] { empty, invalid, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(emptyErrors.TryGetProperty("stock_serial_number_id", out _));
        Assert.True(emptyErrors.TryGetProperty("fault_description", out _));
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_serial_number_id", "contact_id", "fault_description" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_serial_number_id", "contact_id", "fault_description" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task List_ShowsTheLatestFirst_AndFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var other = await factory.AddContactAsync(world.Tenant, "Other Customer SA");
        var firstSerial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        var secondSerial = await SoldSerialAsync(world.Tenant, stock.ItemA, other, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await OpenAsync(owner, firstSerial);
        var second = await OpenAsync(owner, secondSerial);
        using var moved = await owner.PostAsJsonAsync($"{Root}/{first}/status", new { status = "diagnosing" });
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);

        using var all = await owner.GetAtAsync(Root);
        using var byStatus = await owner.GetAtAsync($"{Root}?status=diagnosing");
        using var byContact = await owner.GetAtAsync($"{Root}?contact_id={other}");
        using var bySerial = await owner.GetAtAsync($"{Root}?stock_serial_number_id={firstSerial}");
        using var nobody = await owner.GetAtAsync($"{Root}?contact_id={Guid.NewGuid()}");
        using var noSerial = await owner.GetAtAsync($"{Root}?stock_serial_number_id={Guid.NewGuid()}");
        using var bad = await owner.GetAtAsync($"{Root}?contact_id=nope");

        Assert.Equal(new[] { second, first }, Ids(await all.ReadJsonAsync()));
        Assert.Equal(new[] { first }, Ids(await byStatus.ReadJsonAsync()));
        Assert.Equal(new[] { second }, Ids(await byContact.ReadJsonAsync()));
        Assert.Equal(new[] { first }, Ids(await bySerial.ReadJsonAsync()));
        Assert.Empty(Ids(await nobody.ReadJsonAsync()));
        Assert.Empty(Ids(await noSerial.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheRepairWithItsPartsAndSerial_AndRefusesAStranger()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await OpenAsync(owner, serial);
        using var part = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 2, source_bin_id = stock.Bin });
        Assert.Equal(HttpStatusCode.Created, part.StatusCode);

        using var response = await owner.GetAtAsync($"{Root}/{id}");
        using var byStranger = await stranger.GetAtAsync($"{Root}/{id}");
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, data.GetProperty("id").GetString());
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal(stock.ItemA.ToString(), line.GetProperty("stock_item_id").GetString());
        Assert.Equal(2m, line.GetProperty("quantity").GetDecimal());
        Assert.Equal("in_repair", data.GetProperty("serial").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, byStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Advance_FollowsTheRepairSteps_AndHandsTheSerialBackOnDelivery()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await OpenAsync(owner, serial);

        using var diagnosing = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "diagnosing", diagnosis = "Burnt fuse" });
        using var waiting = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "waiting_parts" });
        using var repairing = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "repairing" });
        using var ready = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "ready", resolution = "Fuse replaced", labour_amount = 80.5 });
        var beforeDelivery = await factory.SerialStatusAsync(serial);
        using var delivered = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "delivered" });

        Assert.Equal("Burnt fuse", (await diagnosing.ReadJsonAsync()).GetProperty("data").GetProperty("diagnosis").GetString());
        Assert.Equal("waiting_parts", (await waiting.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("repairing", (await repairing.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var readyData = (await ready.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Fuse replaced", readyData.GetProperty("resolution").GetString());
        Assert.Equal(80.5m, readyData.GetProperty("labour_amount").GetDecimal());
        Assert.Equal("Burnt fuse", readyData.GetProperty("diagnosis").GetString());
        Assert.Equal("in_repair", beforeDelivery);
        var deliveredData = (await delivered.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("delivered", deliveredData.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, deliveredData.GetProperty("delivered_at").ValueKind);
        Assert.Equal(80.5m, deliveredData.GetProperty("labour_amount").GetDecimal());
        Assert.Equal("delivered", await factory.SerialStatusAsync(serial));
    }

    [Fact]
    public async Task Advance_CanCancelBeforeTheRepairIsReady_AndRefusesEveryOtherStep()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await OpenAsync(owner, serial);

        using var skipped = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "ready" });
        using var cancelled = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "cancelled" });
        using var reopened = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "diagnosing" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/status", new { status = "diagnosing" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, skipped.StatusCode);
        var refusal = await skipped.ReadJsonAsync();
        Assert.Equal("inventory_repair_invalid_transition", refusal.GetProperty("code").GetString());
        Assert.Equal("A repair in status [received] cannot become [ready].", refusal.GetProperty("message").GetString());
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reopened.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("delivered", await factory.SerialStatusAsync(serial));
    }

    [Fact]
    public async Task Advance_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await OpenAsync(owner, serial);

        using var empty = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { });
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "received", diagnosis = new string('x', 5001), resolution = new string('x', 5001), labour_amount = -1 });
        using var decimals = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "diagnosing", labour_amount = 1.234 });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = 4, diagnosis = 5, resolution = 6, labour_amount = "much" });

        foreach (var response in new[] { empty, invalid, decimals, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("status", out _));
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "status", "diagnosis", "resolution", "labour_amount" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await decimals.ReadJsonAsync()).GetProperty("errors").TryGetProperty("labour_amount", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "status", "diagnosis", "resolution", "labour_amount" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task AddPart_TakesTheStockOutAtItsCost_AndAddsItToThePartsAmount()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await OpenAsync(owner, serial);

        using var first = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 3, source_bin_id = stock.Bin });
        using var second = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 1.5, source_bin_id = stock.Bin, lot_id = stock.Lot });
        using var show = await owner.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var line = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(id, line.GetProperty("repair_order_id").GetString());
        Assert.Equal(3m, line.GetProperty("quantity").GetDecimal());
        Assert.Equal(2m, line.GetProperty("unit_cost").GetDecimal());
        Assert.Equal(6m, line.GetProperty("line_total").GetDecimal());
        Assert.Equal(JsonValueKind.String, line.GetProperty("stock_movement_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, line.GetProperty("lot_id").ValueKind);
        var withLot = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(stock.Lot.ToString(), withLot.GetProperty("lot_id").GetString());
        Assert.Equal(3m, withLot.GetProperty("line_total").GetDecimal());
        var repair = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(9m, repair.GetProperty("parts_amount").GetDecimal());
        Assert.Equal(2, repair.GetProperty("lines").GetArrayLength());
        Assert.Equal(495.5m, await factory.BinOnHandAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task AddPart_RefusesMoreThanTheBinHolds_AClosedRepair_AndABinWithoutWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var lost = await factory.AddBinAsync(world.Tenant, stock.Warehouse, "storage", "storage");
        await factory.DeleteZoneAsync(lost.Zone);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await OpenAsync(owner, serial);

        using var tooMuch = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 501, source_bin_id = stock.Bin });
        using var unlocated = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 1, source_bin_id = lost.Bin });
        foreach (var step in new[] { "diagnosing", "repairing", "ready" })
        {
            using var moved = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = step });
            Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        }

        using var closed = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 1, source_bin_id = stock.Bin });
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/parts", new { stock_item_id = stock.ItemA, quantity = 1, source_bin_id = stock.Bin });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal("insufficient_stock", (await tooMuch.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unlocated.StatusCode);
        Assert.Equal("inventory_bin_without_warehouse", (await unlocated.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        var refusal = await closed.ReadJsonAsync();
        Assert.Equal("inventory_repair_closed_for_parts", refusal.GetProperty("code").GetString());
        Assert.Equal("A repair in status [ready] takes no more parts.", refusal.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(500m, await factory.BinOnHandAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task AddPart_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await OpenAsync(owner, serial);

        using var empty = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { });
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = Guid.NewGuid(), quantity = 0, source_bin_id = Guid.NewGuid(), lot_id = Guid.NewGuid() });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = "x", quantity = "many", source_bin_id = 3, lot_id = "y" });

        foreach (var response in new[] { empty, invalid, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "quantity", "source_bin_id" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "quantity", "source_bin_id", "lot_id" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "quantity", "source_bin_id", "lot_id" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Repair");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var serial = await SoldSerialAsync(world.Tenant, stock.ItemA, customer, Today.AddDays(-30), Today.AddDays(60));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await OpenAsync(owner, serial);

        using var read = await reader.GetAtAsync(Root);
        using var open = await reader.PostAsJsonAsync(Root, new { stock_serial_number_id = serial, fault_description = "x" });
        using var advance = await reader.PostAsJsonAsync($"{Root}/{id}/status", new { status = "diagnosing" });
        using var part = await reader.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 1, source_bin_id = stock.Bin });
        using var listByDenied = await denied.GetAtAsync(Root);
        using var listByStranger = await stranger.GetAtAsync(Root);
        using var advanceByStranger = await stranger.PostAsJsonAsync($"{Root}/{id}/status", new { status = "diagnosing" });
        using var partByStranger = await stranger.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = stock.ItemA, quantity = 1, source_bin_id = stock.Bin });

        Assert.Equal(new[] { id }, Ids(await read.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.Forbidden, open.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, advance.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, part.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Empty(Ids(await listByStranger.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.NotFound, advanceByStranger.StatusCode);
        Assert.NotEqual(HttpStatusCode.Created, partByStranger.StatusCode);
    }

    private static string[] Ids(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetString()!)];

    private static async Task<string> OpenAsync(HttpClient client, Guid serial)
    {
        using var response = await client.PostAsJsonAsync(Root, new { stock_serial_number_id = serial, fault_description = "Does not start" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }

    private Task<Guid> SoldSerialAsync(Guid tenant, Guid item, Guid customer, DateOnly warrantyStart, DateOnly warrantyEnd) =>
        factory.AddSerialAsync(tenant, item, $"SN-{Guid.NewGuid():N}", serial =>
        {
            serial.RecordSale(customer, Today.AddDays(-30), 120m, "CHF", "Two years, parts and labour");
            serial.SetWarranty(warrantyStart, warrantyEnd);
        });
}
