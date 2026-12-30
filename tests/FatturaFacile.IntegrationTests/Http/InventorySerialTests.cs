// <copyright file="InventorySerialTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventorySerialTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/serials";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Store_RecordsTheSerial_WithTheDefaultsAndTheAliases()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var start = Today.AddDays(-10);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new
        {
            stock_item_id = stock.ItemA,
            serial_number = "SN-100",
            stock_lot_id = stock.Lot,
            current_warehouse_id = stock.Warehouse,
            current_location_id = stock.Bin,
            warranty_start_date = start.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            warranty_terms = "Return to base",
            customer_id = customer,
            purchase_date = "2026-01-02",
            purchase_value = 120.5,
            purchase_currency = "chf",
            notes = "First unit",
            sales_ddt_id = Guid.NewGuid(),
            invoice_id = Guid.NewGuid(),
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("SN-100", "in_stock", "released", false), (data.GetProperty("serial_number").GetString(), data.GetProperty("status").GetString(), data.GetProperty("compliance_status").GetString(), data.GetProperty("is_restricted").GetBoolean()));
        Assert.Equal(stock.Lot.ToString(), data.GetProperty("lot_id").GetString());
        Assert.Equal(stock.Lot.ToString(), data.GetProperty("stock_lot_id").GetString());
        Assert.Equal(stock.Bin.ToString(), data.GetProperty("current_warehouse_bin_id").GetString());
        Assert.Equal(stock.Bin.ToString(), data.GetProperty("current_location_id").GetString());
        Assert.Equal(24, data.GetProperty("warranty_months").GetInt32());
        Assert.Equal(start.AddMonths(24).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), data.GetProperty("warranty_end_date").GetString());
        Assert.True(data.GetProperty("warranty_active").GetBoolean());
        Assert.True(data.GetProperty("warranty_days_remaining").GetInt32() > 0);
        Assert.Equal("CHF", data.GetProperty("purchase_currency").GetString());
        Assert.Equal(120.5m, data.GetProperty("purchase_value").GetDecimal());
        Assert.Equal("Customer SA", data.GetProperty("customer_name").GetString());
        Assert.Equal(("First unit", "Return to base"), (data.GetProperty("notes").GetString(), data.GetProperty("warranty_terms").GetString()));
        Assert.StartsWith("LOT-", data.GetProperty("lot_number").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("SKU-A-", data.GetProperty("sku").GetString(), StringComparison.Ordinal);
        Assert.Equal("Item A", data.GetProperty("item_name").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("warehouse_name").ValueKind);
        Assert.Equal("B1", data.GetProperty("bin_code").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("sales_ddt_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("invoice_id").ValueKind);
    }

    [Fact]
    public async Task Store_UsesTheWarrantyMonths_ToEndTheWarranty()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        // Started a month ago, so the warranty of a year is running whenever the test runs
        var start = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-30);
        using var months = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-M", warranty_months = 12, warranty_start_date = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var explicitEnd = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-E", warranty_start_date = "2026-02-01", warranty_end_date = "2026-03-01" });
        using var openEnd = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-O", warranty_start_date = "2026-02-01", warranty_end_date = (string?)null });
        using var plain = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-P" });
        using var restricted = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-Q", compliance_status = "quarantine", status = "reserved" });
        using var cleared = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-R", compliance_status = "released" });

        var monthsData = (await months.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((start.AddMonths(12).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 12, true), (monthsData.GetProperty("warranty_end_date").GetString(), monthsData.GetProperty("warranty_months").GetInt32(), monthsData.GetProperty("warranty_active").GetBoolean()));
        Assert.Equal("2026-03-01", (await explicitEnd.ReadJsonAsync()).GetProperty("data").GetProperty("warranty_end_date").GetString());
        Assert.Equal(JsonValueKind.Null, (await openEnd.ReadJsonAsync()).GetProperty("data").GetProperty("warranty_end_date").ValueKind);
        var plainData = (await plain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, plainData.GetProperty("warranty_start_date").ValueKind);
        Assert.Equal(JsonValueKind.Null, plainData.GetProperty("warranty_days_remaining").ValueKind);
        var restrictedData = (await restricted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("quarantine", true, "reserved"), (restrictedData.GetProperty("compliance_status").GetString(), restrictedData.GetProperty("is_restricted").GetBoolean(), restrictedData.GetProperty("status").GetString()));
        Assert.Equal("released", (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
    }

    [Fact]
    public async Task Store_RefusesADuplicateForTheSameItem_ButNotForAnotherItem()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-1" });
        using var duplicate = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-1" });
        using var otherItem = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemB, serial_number = "SN-1" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("serial_number", out _));
        Assert.Equal(HttpStatusCode.Created, otherItem.StatusCode);
    }

    [Fact]
    public async Task Store_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new
        {
            stock_item_id = Guid.NewGuid(),
            serial_number = new string('x', 121),
            lot_id = Guid.NewGuid(),
            status = "lost",
            compliance_status = "weird",
            current_warehouse_id = Guid.NewGuid(),
            current_warehouse_bin_id = Guid.NewGuid(),
            warranty_months = 241,
            warranty_terms = new string('t', 2001),
            customer_id = Guid.NewGuid(),
            notes = new string('n', 2001),
            purchase_value = -1,
            purchase_currency = "EU",
        });
        using var negativeMonths = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-N", warranty_months = -1 });
        using var typed = await owner.PostAsJsonAsync(Root, new { stock_item_id = "x", serial_number = 5, lot_id = "y", status = 1, compliance_status = 2, current_warehouse_id = "z", warranty_months = "many", warranty_start_date = "someday", warranty_end_date = "later", customer_id = "c", sales_ddt_id = "d", invoice_id = "i", purchase_date = "then", purchase_value = "cheap", purchase_currency = 3, notes = 4, warranty_terms = 5 });
        using var endBeforeStart = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "SN-W", warranty_start_date = "2026-05-01", warranty_end_date = "2026-04-01" });

        foreach (var response in new[] { empty, invalid, negativeMonths, typed, endBeforeStart })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "serial_number" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "serial_number", "lot_id", "status", "compliance_status", "current_warehouse_id", "current_warehouse_bin_id", "warranty_months", "warranty_terms", "customer_id", "notes", "purchase_value", "purchase_currency" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await negativeMonths.ReadJsonAsync()).GetProperty("errors").TryGetProperty("warranty_months", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "stock_item_id", "serial_number", "lot_id", "status", "compliance_status", "current_warehouse_id", "warranty_months", "warranty_start_date", "warranty_end_date", "customer_id", "sales_ddt_id", "invoice_id", "purchase_date", "purchase_value", "purchase_currency", "notes", "warranty_terms" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await endBeforeStart.ReadJsonAsync()).GetProperty("errors").TryGetProperty("warranty_end_date", out _));
    }

    [Fact]
    public async Task List_FiltersTheSerials()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var otherWarehouse = await factory.AddWarehouseAsync(world.Tenant);
        var today = Today;
        var covered = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "ALPHA-1", s =>
        {
            s.SetCustomer(customer);
            s.LocateIn(stock.Warehouse);
            s.SetLot(stock.Lot);
            s.SetWarranty(today.AddDays(-5), today.AddDays(30));
        });
        var expired = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "BETA-2", s =>
        {
            s.SetWarranty(today.AddDays(-50), today.AddDays(-1));
            s.Restrict("quarantine", "check", null, DateTime.UtcNow);
            s.LocateIn(otherWarehouse);
        });
        var future = await factory.AddSerialAsync(world.Tenant, stock.ItemB, "GAMMA-3", s =>
        {
            s.SetWarranty(today.AddDays(5), today.AddDays(90));
            s.SetStatus("delivered");
        });
        var bare = await factory.AddSerialAsync(world.Tenant, stock.ItemB, "DELTA-4");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await owner.GetAtAsync(Root);
        using var byItem = await owner.GetAtAsync($"{Root}?stock_item_id={stock.ItemB}");
        using var byLot = await owner.GetAtAsync($"{Root}?lot_id={stock.Lot}");
        using var byStatus = await owner.GetAtAsync($"{Root}?status=delivered");
        using var released = await owner.GetAtAsync($"{Root}?compliance_status=released");
        using var quarantined = await owner.GetAtAsync($"{Root}?compliance_status=quarantine");
        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={otherWarehouse}");
        using var byCustomer = await owner.GetAtAsync($"{Root}?customer_id={customer}");
        using var active = await owner.GetAtAsync($"{Root}?warranty_active=1");
        using var inactive = await owner.GetAtAsync($"{Root}?warranty_active=0");
        using var bySerialText = await owner.GetAtAsync($"{Root}?search=beta");
        using var bySku = await owner.GetAtAsync($"{Root}?search={Uri.EscapeDataString("item b")}");
        using var nobody = await owner.GetAtAsync($"{Root}?customer_id={Guid.NewGuid()}");
        using var bad = await owner.GetAtAsync($"{Root}?lot_id=nope");

        Assert.Equal(new[] { covered, expired, future, bare }.Select(i => i.ToString()).Order(), Ids(await all.ReadJsonAsync()).Order());
        Assert.Equal(new[] { future, bare }.Select(i => i.ToString()).Order(), Ids(await byItem.ReadJsonAsync()).Order());
        Assert.Equal(new[] { covered.ToString() }, Ids(await byLot.ReadJsonAsync()));
        Assert.Equal(new[] { future.ToString() }, Ids(await byStatus.ReadJsonAsync()));
        Assert.Equal(new[] { covered, future, bare }.Select(i => i.ToString()).Order(), Ids(await released.ReadJsonAsync()).Order());
        Assert.Equal(new[] { expired.ToString() }, Ids(await quarantined.ReadJsonAsync()));
        Assert.Equal(new[] { expired.ToString() }, Ids(await byWarehouse.ReadJsonAsync()));
        Assert.Equal(new[] { covered.ToString() }, Ids(await byCustomer.ReadJsonAsync()));
        Assert.Equal(new[] { covered.ToString() }, Ids(await active.ReadJsonAsync()));
        Assert.Equal(new[] { expired, future, bare }.Select(i => i.ToString()).Order(), Ids(await inactive.ReadJsonAsync()).Order());
        Assert.Equal(new[] { expired.ToString() }, Ids(await bySerialText.ReadJsonAsync()));
        Assert.Equal(new[] { future, bare }.Select(i => i.ToString()).Order(), Ids(await bySku.ReadJsonAsync()).Order());
        Assert.Empty(Ids(await nobody.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheSerial_Or404()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var other = await factory.SeedInventoryWorldAsync("OtherSerial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "SHOW-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var found = await owner.GetAtAsync($"{Root}/{id}");
        using var missing = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}");
        using var foreign = await stranger.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        var data = (await found.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("SHOW-1", "released", 24), (data.GetProperty("serial_number").GetString(), data.GetProperty("compliance_status").GetString(), data.GetProperty("warranty_months").GetInt32()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("customer_name").ValueKind);
        Assert.False(data.GetProperty("warranty_active").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    [Fact]
    public async Task Show_NamesAPersonCustomer()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var person = await factory.AddContactAsync(world.Tenant, "x", configure: c => c.SetLegalProfile(LegalTypes.Person, null, "Ada", "Lovelace"));
        var blank = await factory.AddContactAsync(world.Tenant, "x", configure: c => c.SetLegalProfile(LegalTypes.Person, null, null, null));
        var withPerson = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "P-1", s => s.SetCustomer(person));
        var withBlank = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "P-2", s => s.SetCustomer(blank));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var named = await owner.GetAtAsync($"{Root}/{withPerson}");
        using var unnamed = await owner.GetAtAsync($"{Root}/{withBlank}");

        Assert.Equal("Ada Lovelace", (await named.ReadJsonAsync()).GetProperty("data").GetProperty("customer_name").GetString());
        Assert.Equal(JsonValueKind.Null, (await unnamed.ReadJsonAsync()).GetProperty("data").GetProperty("customer_name").ValueKind);
    }

    [Fact]
    public async Task Update_ChangesTheSentFields_AndClearsTheNullOnes()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "UPD-1", s =>
        {
            s.SetCustomer(customer);
            s.SetNotes("old");
            s.SetWarranty(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var changed = await owner.PatchAsJsonAsync($"{Root}/{id}", new { status = "delivered", current_warehouse_id = stock.Warehouse, current_warehouse_bin_id = stock.OtherBin, lot_id = stock.Lot, warranty_months = 36, warranty_terms = "Extended", sales_ddt_id = Guid.NewGuid(), invoice_id = Guid.NewGuid(), notes = "new" });
        using var untouched = await owner.PatchAsJsonAsync($"{Root}/{id}", new { });
        using var cleared = await owner.PatchAsJsonAsync($"{Root}/{id}", new { customer_id = (Guid?)null, notes = (string?)null, lot_id = (Guid?)null, sales_ddt_id = (Guid?)null });
        using var warranty = await owner.PatchAsJsonAsync($"{Root}/{id}", new { warranty_start_date = "2026-06-01", warranty_end_date = "2026-09-01" });
        using var startOnly = await owner.PatchAsJsonAsync($"{Root}/{id}", new { warranty_start_date = "2026-07-01" });
        using var endCleared = await owner.PatchAsJsonAsync($"{Root}/{id}", new { warranty_end_date = (string?)null });
        using var restricted = await owner.PatchAsJsonAsync($"{Root}/{id}", new { compliance_status = "blocked" });
        using var released = await owner.PatchAsJsonAsync($"{Root}/{id}", new { compliance_status = "released" });

        var data = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("delivered", 36, "Extended", "new"), (data.GetProperty("status").GetString(), data.GetProperty("warranty_months").GetInt32(), data.GetProperty("warranty_terms").GetString(), data.GetProperty("notes").GetString()));
        Assert.Equal(stock.OtherBin.ToString(), data.GetProperty("current_warehouse_bin_id").GetString());
        Assert.Equal("Customer SA", data.GetProperty("customer_name").GetString());
        Assert.Equal("delivered", (await untouched.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("customer_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("notes").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("lot_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedData.GetProperty("sales_ddt_id").ValueKind);
        var warrantyData = (await warranty.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("2026-06-01", "2026-09-01"), (warrantyData.GetProperty("warranty_start_date").GetString(), warrantyData.GetProperty("warranty_end_date").GetString()));
        Assert.Equal("2026-09-01", (await startOnly.ReadJsonAsync()).GetProperty("data").GetProperty("warranty_end_date").GetString());
        Assert.Equal(JsonValueKind.Null, (await endCleared.ReadJsonAsync()).GetProperty("data").GetProperty("warranty_end_date").ValueKind);
        var restrictedData = (await restricted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("blocked", true), (restrictedData.GetProperty("compliance_status").GetString(), restrictedData.GetProperty("is_restricted").GetBoolean()));
        var releasedData = (await released.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("released", false), (releasedData.GetProperty("compliance_status").GetString(), releasedData.GetProperty("is_restricted").GetBoolean()));
    }

    [Fact]
    public async Task Update_RefusesBadValues_AndUnknownSerials()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "UPD-2", s => s.SetWarranty(new DateOnly(2026, 6, 1), new DateOnly(2026, 9, 1)));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await owner.PatchAsJsonAsync($"{Root}/{id}", new { lot_id = Guid.NewGuid(), status = "lost", compliance_status = "weird", current_warehouse_id = Guid.NewGuid(), current_warehouse_bin_id = Guid.NewGuid(), warranty_months = 999, customer_id = Guid.NewGuid() });
        using var nulls = await owner.PatchAsJsonAsync($"{Root}/{id}", new { status = (string?)null, compliance_status = (string?)null });
        using var endBeforeStart = await owner.PatchAsJsonAsync($"{Root}/{id}", new { warranty_end_date = "2026-05-01" });
        using var missing = await owner.PatchAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { notes = "x" });

        foreach (var response in new[] { invalid, nulls, endBeforeStart })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "lot_id", "status", "compliance_status", "current_warehouse_id", "current_warehouse_bin_id", "warranty_months", "customer_id" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        var nullErrors = (await nulls.ReadJsonAsync()).GetProperty("errors");
        Assert.True(nullErrors.TryGetProperty("status", out _));
        Assert.True(nullErrors.TryGetProperty("compliance_status", out _));
        Assert.True((await endBeforeStart.ReadJsonAsync()).GetProperty("errors").TryGetProperty("warranty_end_date", out _));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Block_RestrictsTheSerial_WithTheReasonAndTheStatus()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var first = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "BLK-1");
        var second = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "BLK-2");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var blocked = await owner.PostAsJsonAsync($"{Root}/{first}/block", new { reason = "Suspect batch", cascade_downstream = true });
        using var quarantined = await owner.PostAsJsonAsync($"{Root}/{second}/block", new { reason = "Check it", compliance_status = "quarantine" });
        using var released = await owner.PostAsJsonAsync($"{Root}/{first}/release", new { });
        using var again = await owner.PostAsJsonAsync($"{Root}/{first}/block", new { reason = "Second look" });

        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        var data = (await blocked.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("blocked", true, "Suspect batch"), (data.GetProperty("compliance_status").GetString(), data.GetProperty("is_restricted").GetBoolean(), data.GetProperty("block_reason").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("blocked_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("blocked_by").ValueKind);
        Assert.Equal("quarantine", (await quarantined.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        var againData = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("blocked", "Second look"), (againData.GetProperty("compliance_status").GetString(), againData.GetProperty("block_reason").GetString()));
    }

    [Fact]
    public async Task Block_ValidatesTheBody_AndFindsTheSerial()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "BLK-3");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsync($"{Root}/{id}/block", content: null);
        using var tooShort = await owner.PostAsJsonAsync($"{Root}/{id}/block", new { reason = "ab" });
        using var tooLong = await owner.PostAsJsonAsync($"{Root}/{id}/block", new { reason = new string('r', 1001) });
        using var badStatus = await owner.PostAsJsonAsync($"{Root}/{id}/block", new { reason = "Valid reason", compliance_status = "released" });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{id}/block", new { reason = 5, compliance_status = 7, cascade_downstream = "maybe" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/block", new { reason = "Valid reason" });

        foreach (var response in new[] { empty, tooShort, tooLong, badStatus, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reason", out _));
        Assert.True((await tooShort.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reason", out _));
        Assert.True((await tooLong.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reason", out _));
        Assert.True((await badStatus.ReadJsonAsync()).GetProperty("errors").TryGetProperty("compliance_status", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "reason", "compliance_status", "cascade_downstream" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Quarantine_DefaultsToQuarantine_AndTakesAnOptionalReason()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var plain = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "QUA-1");
        var withReason = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "QUA-2");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsync($"{Root}/{plain}/quarantine", content: null);
        using var blocked = await owner.PostAsJsonAsync($"{Root}/{withReason}/quarantine", new { reason = "Because", compliance_status = "blocked" });
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{plain}/quarantine", new { reason = new string('r', 1001), compliance_status = "released" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/quarantine", new { });

        var emptyData = (await empty.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("quarantine", true), (emptyData.GetProperty("compliance_status").GetString(), emptyData.GetProperty("is_restricted").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, emptyData.GetProperty("block_reason").ValueKind);
        var blockedData = (await blocked.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("blocked", "Because"), (blockedData.GetProperty("compliance_status").GetString(), blockedData.GetProperty("block_reason").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        Assert.True(invalidErrors.TryGetProperty("reason", out _));
        Assert.True(invalidErrors.TryGetProperty("compliance_status", out _));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Release_ClearsTheRestriction_AndWritesTheReasonInTheNotes()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var plain = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "REL-1", s => s.Restrict("blocked", "x", null, DateTime.UtcNow));
        var noted = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "REL-2", s =>
        {
            s.Restrict("quarantine", "x", null, DateTime.UtcNow);
            s.SetNotes("Earlier note");
        });
        var fresh = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "REL-3", s => s.Restrict("quarantine", "x", null, DateTime.UtcNow));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var withoutReason = await owner.PostAsync($"{Root}/{plain}/release", content: null);
        using var appended = await owner.PostAsJsonAsync($"{Root}/{noted}/release", new { reason = "Inspected" });
        using var firstNote = await owner.PostAsJsonAsync($"{Root}/{fresh}/release", new { reason = "All good" });
        using var tooLong = await owner.PostAsJsonAsync($"{Root}/{plain}/release", new { reason = new string('r', 1001) });
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/release", new { });

        var data = (await withoutReason.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("released", false), (data.GetProperty("compliance_status").GetString(), data.GetProperty("is_restricted").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("block_reason").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("blocked_at").ValueKind);
        Assert.Equal(("released", "Earlier note\nReleased: Inspected"), await factory.SerialStateAsync(noted));
        Assert.Equal(("released", "Released: All good"), await factory.SerialStateAsync(fresh));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Restrictions_NeedThePermissionToBlockSerials()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "PERM-1");
        var writer = await factory.AddWriterAsync(world.Tenant);
        var granted = await factory.AddMemberWithPermissionsAsync(world.Tenant, "inventory.write", "inventory.serials.block");
        var groupGrant = await factory.AddMemberWithPermissionsAsync(world.Tenant, "inventory.write", "inventory.serials.*");
        using var plain = await factory.CreateBearerClientAsync(writer);
        using var allowed = await factory.CreateBearerClientAsync(granted);
        using var group = await factory.CreateBearerClientAsync(groupGrant);

        using var block = await plain.PostAsJsonAsync($"{Root}/{id}/block", new { reason = "Valid reason" });
        using var quarantine = await plain.PostAsJsonAsync($"{Root}/{id}/quarantine", new { });
        using var release = await plain.PostAsJsonAsync($"{Root}/{id}/release", new { });
        using var allowedBlock = await allowed.PostAsJsonAsync($"{Root}/{id}/block", new { reason = "Valid reason" });
        using var groupRelease = await group.PostAsJsonAsync($"{Root}/{id}/release", new { });

        Assert.Equal(HttpStatusCode.Forbidden, block.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, quarantine.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, release.StatusCode);
        Assert.Equal("inventory_serial_block_denied", (await block.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, allowedBlock.StatusCode);
        Assert.Equal(HttpStatusCode.OK, groupRelease.StatusCode);
    }

    [Fact]
    public async Task Access_FollowsTheModuleAndTheTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Serial");
        var other = await factory.SeedInventoryWorldAsync("OtherSerial");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, "ACC-1");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var read = await reader.GetAtAsync(Root);
        using var show = await reader.GetAtAsync($"{Root}/{id}");
        using var write = await reader.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, serial_number = "ACC-2" });
        using var update = await reader.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var block = await reader.PostAsJsonAsync($"{Root}/{id}/block", new { reason = "Valid reason" });
        using var listByDenied = await denied.GetAtAsync(Root);
        using var listByStranger = await stranger.GetAtAsync(Root);
        using var updateByStranger = await stranger.PatchAsJsonAsync($"{Root}/{id}", new { notes = "x" });
        using var blockByStranger = await stranger.PostAsJsonAsync($"{Root}/{id}/block", new { reason = "Valid reason" });

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, block.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Empty(Ids(await listByStranger.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.NotFound, updateByStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, blockByStranger.StatusCode);
    }

    private static string[] Ids(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetString()!)];
}
