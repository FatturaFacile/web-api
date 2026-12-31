// <copyright file="InventoryLotsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryLotsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/lots";

    [Fact]
    public async Task Store_FillsTheDefaultsFromTheItem_AndShowReadsTheLotBack()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var supplier = await AddSupplierAsync(world.Tenant, "Acme Foods");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var shelf = await owner.PatchAsJsonAsync($"{InventoryTestSupport.Root}/items/{stock.ItemB}", new { shelf_life_days = 30, alert_lead_days = 5 });
        Assert.Equal(HttpStatusCode.OK, shelf.StatusCode);

        // Made a few days ago, so that the lot is still good whenever the test runs
        var made = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-5);

        using var created = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemB, lot_number = "L-NEW", manufacturing_date = Iso(made), supplier_id = supplier, supplier_lot_number = "SUP-1", certification_scheme = "organic", certification_reference = "CERT-9", coa_reference = "COA-1", notes = "first lot" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetString();
        using var shown = await owner.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("L-NEW", data.GetProperty("lot_number").GetString());
        Assert.Equal("raw_material", data.GetProperty("lot_level").GetString());
        Assert.Equal(Iso(made.AddDays(30)), data.GetProperty("expiration_date").GetString());
        Assert.Equal(Iso(made.AddDays(25)), data.GetProperty("removal_alert_date").GetString());
        Assert.Equal(Iso(made), data.GetProperty("production_date").GetString());
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), data.GetProperty("received_at").GetString());
        Assert.Equal("Acme Foods", data.GetProperty("supplier_name").GetString());
        Assert.Equal("organic", data.GetProperty("certification_scheme").GetString());
        Assert.False(data.GetProperty("is_quarantined").GetBoolean());
        Assert.Equal(0m, data.GetProperty("on_hand_quantity").GetDecimal());
        Assert.StartsWith("SKU-B", data.GetProperty("sku").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Array, detail.GetProperty("serial_numbers").ValueKind);
        Assert.Equal("released", detail.GetProperty("compliance_status").GetString());
    }

    [Fact]
    public async Task Store_UsesTheBestBeforeDateForTheRemovalAlert_WhenTheItemSaysSo()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var shelf = await owner.PatchAsJsonAsync($"{InventoryTestSupport.Root}/items/{stock.ItemB}", new { alert_lead_days = 3, expiry_basis = "best_before_date" });
        Assert.Equal(HttpStatusCode.OK, shelf.StatusCode);

        using var withBest = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemB, lot_number = "BB-1", best_before_date = "2026-06-10", expiration_date = "2026-07-01", lot_level = "packaged", serial_or_sscc = "SSCC-1", received_at = "2026-05-01", production_date = "2026-04-01" });
        using var expiryOnly = await owner.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemB, lot_number = "BB-2", expiration_date = "2026-07-01" });

        var first = (await withBest.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2026-06-07", first.GetProperty("removal_alert_date").GetString());
        Assert.Equal("packaged", first.GetProperty("lot_level").GetString());
        Assert.Equal("2026-04-01", first.GetProperty("manufacturing_date").GetString());
        Assert.Equal("2026-05-01", first.GetProperty("received_at").GetString());
        Assert.Equal("2026-06-28", (await expiryOnly.ReadJsonAsync()).GetProperty("data").GetProperty("removal_alert_date").GetString());
    }

    [Fact]
    public async Task Store_ValidatesTheBody_AndRefusesADuplicateLotNumber()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var valid = new Dictionary<string, object?> { ["stock_item_id"] = stock.ItemB, ["lot_number"] = "VAL-1" };

        async Task<HttpResponseMessage> With(string key, object? value) =>
            await owner.PostAsJsonAsync(Root, new Dictionary<string, object?>(valid) { [key] = value });

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        var invalid = new List<HttpResponseMessage>
        {
            await With("stock_item_id", Guid.NewGuid()),
            await With("stock_item_id", 5),
            await With("lot_number", new string('x', 101)),
            await With("lot_level", "pallet"),
            await With("product_id", Guid.NewGuid()),
            await With("supplier_id", Guid.NewGuid()),
            await With("expiration_date", "not-a-date"),
            await With("compliance_status", "weird"),
            await With("is_quarantined", "maybe"),
            await With("block_reason", new string('r', 1001)),
            await With("certification_scheme", new string('s', 101)),
            await With("certification_reference", new string('c', 151)),
            await With("coa_reference", new string('c', 151)),
            await With("serial_or_sscc", new string('c', 101)),
            await With("supplier_lot_number", new string('c', 101)),
            await With("notes", new string('n', 2001)),
        };

        using var first = await owner.PostAsJsonAsync(Root, valid);
        using var duplicate = await owner.PostAsJsonAsync(Root, valid);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("stock_item_id", out _));
        Assert.True(errors.TryGetProperty("lot_number", out _));
        foreach (var response in invalid)
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            response.Dispose();
        }

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsSent_AndKeepsTheComplianceStatusInStep()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateLotAsync(owner, stock.ItemB, "UPD-1", new { expiration_date = "2026-09-01", notes = "keep me" });

        using var renumber = await owner.PatchAsJsonAsync($"{Root}/{id}", new { lot_number = "UPD-2", expiration_date = (string?)null, supplier_lot_number = "S-9", best_before_date = "2026-08-01", removal_alert_date = "2026-07-01", received_at = "2026-01-02" });
        using var quarantine = await owner.PatchAsJsonAsync($"{Root}/{id}", new { compliance_status = "quarantine", block_reason = "lab check" });
        using var released = await owner.PatchAsJsonAsync($"{Root}/{id}", new { is_quarantined = false });
        using var flagged = await owner.PatchAsJsonAsync($"{Root}/{id}", new { is_quarantined = true });
        using var production = await owner.PatchAsJsonAsync($"{Root}/{id}", new { production_date = "2026-01-05", manufacturing_date = (string?)null, certification_date = "2026-01-06", certification_reference = "C-1", certification_scheme = "gmp", coa_reference = "COA-2", product_id = (Guid?)null, serial_or_sscc = "S", lot_level = "packaged" });
        using var untouched = await owner.PatchAsJsonAsync($"{Root}/{id}", new { });

        var renumbered = (await renumber.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("UPD-2", renumbered.GetProperty("lot_number").GetString());
        Assert.Equal(JsonValueKind.Null, renumbered.GetProperty("expiration_date").ValueKind);
        Assert.Equal("keep me", renumbered.GetProperty("notes").GetString());
        Assert.Equal("2026-01-02", renumbered.GetProperty("received_at").GetString());
        var quarantined = (await quarantine.ReadJsonAsync()).GetProperty("data");
        Assert.True(quarantined.GetProperty("is_quarantined").GetBoolean());
        Assert.Equal("quarantine", quarantined.GetProperty("compliance_status").GetString());
        Assert.Equal("lab check", quarantined.GetProperty("block_reason").GetString());
        var back = (await released.ReadJsonAsync()).GetProperty("data");
        Assert.False(back.GetProperty("is_quarantined").GetBoolean());
        Assert.Equal("released", back.GetProperty("compliance_status").GetString());
        Assert.Equal("quarantine", (await flagged.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        var final = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("2026-01-05", final.GetProperty("manufacturing_date").GetString());
        Assert.Equal("gmp", final.GetProperty("certification_scheme").GetString());
        Assert.Equal("packaged", final.GetProperty("lot_level").GetString());
        Assert.Equal(HttpStatusCode.OK, production.StatusCode);
    }

    [Fact]
    public async Task Update_RefusesADuplicateNumber_NullsOnRequiredFields_AndUnknownLots()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await CreateLotAsync(owner, stock.ItemB, "DUP-1");
        _ = await CreateLotAsync(owner, stock.ItemB, "DUP-2");

        using var duplicate = await owner.PatchAsJsonAsync($"{Root}/{first}", new { lot_number = "DUP-2" });
        using var same = await owner.PatchAsJsonAsync($"{Root}/{first}", new { lot_number = "DUP-1" });
        using var nullNumber = await owner.PatchAsJsonAsync($"{Root}/{first}", new { lot_number = (string?)null });
        using var nullItem = await owner.PatchAsJsonAsync($"{Root}/{first}", new { stock_item_id = (Guid?)null });
        using var otherItem = await owner.PatchAsJsonAsync($"{Root}/{first}", new { stock_item_id = stock.ItemA });
        using var missing = await owner.PatchAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { notes = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullNumber.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullItem.StatusCode);
        Assert.Equal(HttpStatusCode.OK, otherItem.StatusCode);
        Assert.Equal(stock.ItemB.ToString(), (await otherItem.ReadJsonAsync()).GetProperty("data").GetProperty("stock_item_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersTheLots_AndSortsTheOnesThatExpireFirstAtTheTop()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var supplier = await AddSupplierAsync(world.Tenant, "Filter Supplier");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var soon = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var later = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(400).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var past = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-3).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        _ = await CreateLotAsync(owner, stock.ItemB, "F-NONE");
        _ = await CreateLotAsync(owner, stock.ItemB, "F-LATER", new { expiration_date = later, lot_level = "packaged", supplier_id = supplier, coa_reference = "REF-ZZ" });
        _ = await CreateLotAsync(owner, stock.ItemB, "F-SOON", new { expiration_date = soon });
        _ = await CreateLotAsync(owner, stock.ItemB, "F-PAST", new { expiration_date = past });
        _ = await CreateLotAsync(owner, stock.ItemB, "F-QUAR", new { compliance_status = "quarantine", supplier_lot_number = "SUPPLIER-LOT-X" });

        var all = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemB}");
        var expiring = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemB}&expiring_within_days=10");
        var expired = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemB}&compliance_status=expired");
        var quarantined = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemB}&compliance_status=quarantine");
        var flagged = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemB}&is_quarantined=true");
        var notFlagged = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemB}&is_quarantined=0");
        var packaged = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemB}&lot_level=packaged");
        var bySupplier = await ListNumbersAsync(owner, $"?supplier_id={supplier}");
        var byLotNumber = await ListNumbersAsync(owner, "?search=f-soon");
        var bySupplierLot = await ListNumbersAsync(owner, "?search=supplier-lot-x");
        var byCoa = await ListNumbersAsync(owner, "?search=ref-zz");
        var byItem = await ListNumbersAsync(owner, "?search=sku-b");
        var otherItem = await ListNumbersAsync(owner, $"?stock_item_id={stock.ItemA}");
        using var badUuid = await owner.GetAtAsync($"{Root}?stock_item_id=nope");
        using var badInt = await owner.GetAtAsync($"{Root}?expiring_within_days=soon");
        using var values = await owner.GetAtAsync($"{Root}?grid_values=lot_number");

        Assert.Equal(new[] { "F-PAST", "F-SOON", "F-LATER", "F-NONE", "F-QUAR" }, all);
        Assert.Equal(new[] { "F-PAST", "F-SOON" }, expiring);
        Assert.Equal(new[] { "F-PAST" }, expired);
        Assert.Equal(new[] { "F-QUAR" }, quarantined);
        Assert.Equal(new[] { "F-QUAR" }, flagged);
        Assert.DoesNotContain("F-QUAR", notFlagged);
        Assert.Equal(new[] { "F-LATER" }, packaged);
        Assert.Equal(new[] { "F-LATER" }, bySupplier);
        Assert.Equal(new[] { "F-SOON" }, byLotNumber);
        Assert.Equal(new[] { "F-QUAR" }, bySupplierLot);
        Assert.Equal(new[] { "F-LATER" }, byCoa);
        Assert.True(byItem.Count >= 5);
        Assert.Contains("LOT-", string.Join(',', otherItem), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badUuid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badInt.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Show_ListsTheStockPerBin_AndTheSerialNumbers_AndStockSummarisesPerWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var serial = new StockSerialNumber(stock.ItemA, "SER-1");
            serial.AssignTenant(world.Tenant);
            serial.Place(StockSerialNumber.InStock, stock.Bin, stock.Lot);
            serial.SetWarranty(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
            _ = ctx.StockSerialNumbers.Add(serial);
            var quant = await ctx.StockQuants.IgnoreQueryFilters().SingleAsync(q => q.LotId == stock.Lot);
            quant.SetReserved(20m);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });

        using var shown = await owner.GetAtAsync($"{Root}/{stock.Lot}");
        using var byWarehouse = await owner.GetAtAsync($"{Root}/stock?stock_item_id={stock.ItemA}&warehouse_id={stock.Warehouse}");
        using var otherWarehouse = await owner.GetAtAsync($"{Root}/stock?warehouse_id={Guid.NewGuid()}");
        using var certified = await owner.GetAtAsync($"{Root}/stock?certification_reference=none");
        using var otherItem = await owner.GetAtAsync($"{Root}/stock?stock_item_id={stock.ItemB}");
        using var unfiltered = await owner.GetAtAsync($"{Root}/stock");
        using var badUuid = await owner.GetAtAsync($"{Root}/stock?warehouse_id=bad");

        var lot = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(500m, lot.GetProperty("on_hand_quantity").GetDecimal());
        Assert.Equal(480m, lot.GetProperty("available_quantity").GetDecimal());
        var quant = lot.GetProperty("quants")[0];
        Assert.Equal(stock.Bin.ToString(), quant.GetProperty("warehouse_bin_id").GetString());
        Assert.Equal(stock.Warehouse.ToString(), quant.GetProperty("warehouse_id").GetString());
        Assert.StartsWith("Warehouse", quant.GetProperty("warehouse_name").GetString(), StringComparison.Ordinal);
        Assert.Equal(480m, quant.GetProperty("quantity_available").GetDecimal());
        var serialRow = lot.GetProperty("serial_numbers")[0];
        Assert.Equal("SER-1", serialRow.GetProperty("serial_number").GetString());
        Assert.Equal("released", serialRow.GetProperty("compliance_status").GetString());
        Assert.Equal("2027-01-01", serialRow.GetProperty("warranty_end_date").GetString());

        var rows = (await byWarehouse.ReadJsonAsync()).GetProperty("data");
        Assert.Single(rows.EnumerateArray());
        Assert.Equal(500m, rows[0].GetProperty("quantity_on_hand").GetDecimal());
        Assert.Equal(20m, rows[0].GetProperty("quantity_reserved").GetDecimal());
        Assert.Equal(stock.Warehouse.ToString(), rows[0].GetProperty("warehouse_id").GetString());
        Assert.Empty((await otherWarehouse.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await certified.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await otherItem.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.NotEmpty((await unfiltered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badUuid.StatusCode);
    }

    [Fact]
    public async Task Stock_FiltersByCertificationReference()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var patched = await owner.PatchAsJsonAsync($"{Root}/{stock.Lot}", new { certification_reference = "CERT-7", certification_scheme = "organic", certification_date = "2026-03-01" });

        using var found = await owner.GetAtAsync($"{Root}/stock?certification_reference=CERT-7");

        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        var rows = (await found.ReadJsonAsync()).GetProperty("data");
        Assert.Single(rows.EnumerateArray());
        Assert.Equal("organic", rows[0].GetProperty("certification_scheme").GetString());
        Assert.Equal("2026-03-01", rows[0].GetProperty("certification_date").GetString());
    }

    [Fact]
    public async Task Block_RestrictsTheLotAndItsSerials_AndReleaseLiftsTheRestriction()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var serial = new StockSerialNumber(stock.ItemA, "SER-B1");
            serial.AssignTenant(world.Tenant);
            serial.Place(StockSerialNumber.InStock, stock.Bin, stock.Lot);
            var sold = new StockSerialNumber(stock.ItemA, "SER-B2");
            sold.AssignTenant(world.Tenant);
            sold.Place("sold", null, stock.Lot);
            ctx.StockSerialNumbers.AddRange(serial, sold);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });

        using var noReason = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/block", new { });
        using var shortReason = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/block", new { reason = "no" });
        using var badStatus = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/block", new { reason = "Recall notice", compliance_status = "released" });
        using var blocked = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/block", new { reason = "Recall notice" });
        var blockedLot = (await blocked.ReadJsonAsync()).GetProperty("data");
        using var detail = await owner.GetAtAsync($"{Root}/{stock.Lot}");
        using var released = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/release", new { reason = "Cleared by QA" });
        using var detailAfter = await owner.GetAtAsync($"{Root}/{stock.Lot}");
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/block", new { reason = "Whatever" });
        using var emptyRelease = await owner.PostAsync($"{Root}/{stock.Lot}/release", content: null);
        using var longRelease = await owner.PostAsJsonAsync($"{Root}/{stock.Lot}/release", new { reason = new string('r', 1001) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        Assert.Equal("blocked", blockedLot.GetProperty("compliance_status").GetString());
        Assert.True(blockedLot.GetProperty("is_quarantined").GetBoolean());
        Assert.Equal("Recall notice", blockedLot.GetProperty("block_reason").GetString());
        Assert.NotEqual(JsonValueKind.Null, blockedLot.GetProperty("blocked_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, blockedLot.GetProperty("blocked_by").ValueKind);
        var serials = (await detail.ReadJsonAsync()).GetProperty("data").GetProperty("serial_numbers").EnumerateArray().ToDictionary(s => s.GetProperty("serial_number").GetString()!, s => s.GetProperty("compliance_status").GetString());
        Assert.Equal("blocked", serials["SER-B1"]);
        Assert.Equal("released", serials["SER-B2"]);
        var releasedLot = (await released.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("released", releasedLot.GetProperty("compliance_status").GetString());
        Assert.False(releasedLot.GetProperty("is_quarantined").GetBoolean());
        Assert.Equal(JsonValueKind.Null, releasedLot.GetProperty("block_reason").ValueKind);
        Assert.Contains("[Released] Cleared by QA", releasedLot.GetProperty("notes").GetString(), StringComparison.Ordinal);
        var after = (await detailAfter.ReadJsonAsync()).GetProperty("data").GetProperty("serial_numbers").EnumerateArray().Select(s => s.GetProperty("compliance_status").GetString());
        Assert.All(after, status => Assert.Equal("released", status));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, emptyRelease.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longRelease.StatusCode);
    }

    [Fact]
    public async Task Quarantine_DefaultsToQuarantine_AcceptsBlocked_AndCascadesToTheLotsMadeFromIt()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var raw = await CreateLotAsync(owner, stock.ItemB, "RAW-1");
        var middle = await CreateLotAsync(owner, stock.ItemB, "MID-1");
        var top = await CreateLotAsync(owner, stock.ItemB, "TOP-1");
        var unrelated = await CreateLotAsync(owner, stock.ItemB, "FREE-1");
        using var link1 = await owner.PostAsJsonAsync($"{Root}/{middle}/components", new { component_lot_id = raw, quantity_consumed = 2.5m });
        using var link2 = await owner.PostAsJsonAsync($"{Root}/{top}/components", new { component_lot_id = middle });
        Assert.Equal(HttpStatusCode.Created, link1.StatusCode);
        Assert.Equal(HttpStatusCode.Created, link2.StatusCode);

        using var plain = await owner.PostAsync($"{Root}/{unrelated}/quarantine", content: null);
        using var invalid = await owner.PostAsJsonAsync($"{Root}/{unrelated}/quarantine", new { compliance_status = "released" });
        using var cascade = await owner.PostAsJsonAsync($"{Root}/{raw}/quarantine", new { reason = "Contaminated supplier batch", cascade_downstream = true, compliance_status = "blocked", move_stock = false });

        Assert.Equal("quarantine", (await plain.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cascade.StatusCode);
        using var middleShown = await owner.GetAtAsync($"{Root}/{middle}");
        using var topShown = await owner.GetAtAsync($"{Root}/{top}");
        var middleLot = (await middleShown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("blocked", middleLot.GetProperty("compliance_status").GetString());
        Assert.Equal("[Cascade from RAW-1] Contaminated supplier batch", middleLot.GetProperty("block_reason").GetString());
        Assert.Equal("blocked", (await topShown.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());

        using var releaseCascade = await owner.PostAsJsonAsync($"{Root}/{raw}/release", new { cascade_downstream = true });
        using var topAfter = await owner.GetAtAsync($"{Root}/{top}");
        Assert.Equal(HttpStatusCode.OK, releaseCascade.StatusCode);
        Assert.Equal("released", (await topAfter.ReadJsonAsync()).GetProperty("data").GetProperty("compliance_status").GetString());
    }

    [Fact]
    public async Task Restrictions_NeedTheBlockPermission()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var writerClient = await factory.CreateBearerClientAsync(writer);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);

        using var block = await writerClient.PostAsJsonAsync($"{Root}/{stock.Lot}/block", new { reason = "Because" });
        using var quarantine = await writerClient.PostAsJsonAsync($"{Root}/{stock.Lot}/quarantine", new { });
        using var release = await writerClient.PostAsJsonAsync($"{Root}/{stock.Lot}/release", new { });
        using var allowed = await admin.PostAsJsonAsync($"{Root}/{stock.Lot}/block", new { reason = "Because" });

        Assert.Equal(HttpStatusCode.Forbidden, block.StatusCode);
        Assert.Equal("inventory_lot_block_denied", (await block.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, quarantine.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, release.StatusCode);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
    }

    [Fact]
    public async Task Restrictions_AreOpenToAMemberWhoseGrantsCoverThePermission()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var grantee = await AddMemberAsync(world.Tenant, "inventory.write", "inventory.lots.*");
        var wildcard = await AddMemberAsync(world.Tenant, "inventory.write", "inventory.lots.block");
        using var granted = await factory.CreateBearerClientAsync(grantee);
        using var explicitGrant = await factory.CreateBearerClientAsync(wildcard);

        using var viaGroup = await granted.PostAsJsonAsync($"{Root}/{stock.Lot}/quarantine", new { });
        using var viaExact = await explicitGrant.PostAsJsonAsync($"{Root}/{stock.Lot}/release", new { });

        Assert.Equal(HttpStatusCode.OK, viaGroup.StatusCode);
        Assert.Equal(HttpStatusCode.OK, viaExact.StatusCode);
    }

    [Fact]
    public async Task Components_RecordTheGenealogy_AndRefuseALoop()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await CreateLotAsync(owner, stock.ItemB, "GEN-A");
        var b = await CreateLotAsync(owner, stock.ItemB, "GEN-B");
        var c = await CreateLotAsync(owner, stock.ItemB, "GEN-C");
        var order = Guid.NewGuid();

        using var ab = await owner.PostAsJsonAsync($"{Root}/{b}/components", new { component_lot_id = a, quantity_consumed = 1.5m, production_order_id = order, notes = "mixed" });
        using var bc = await owner.PostAsJsonAsync($"{Root}/{c}/components", new { component_lot_id = b });
        using var self = await owner.PostAsJsonAsync($"{Root}/{a}/components", new { component_lot_id = a });
        using var direct = await owner.PostAsJsonAsync($"{Root}/{a}/components", new { component_lot_id = b });
        using var indirect = await owner.PostAsJsonAsync($"{Root}/{a}/components", new { component_lot_id = c });
        using var missingComponent = await owner.PostAsJsonAsync($"{Root}/{a}/components", new { component_lot_id = Guid.NewGuid() });
        using var noComponent = await owner.PostAsJsonAsync($"{Root}/{a}/components", new { });
        using var badQuantity = await owner.PostAsJsonAsync($"{Root}/{a}/components", new { component_lot_id = c, quantity_consumed = 0 });
        using var longNotes = await owner.PostAsJsonAsync($"{Root}/{a}/components", new { component_lot_id = c, notes = new string('n', 1001) });
        using var missingLot = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/components", new { component_lot_id = a });

        var link = (await ab.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, ab.StatusCode);
        Assert.Equal(b.ToString(), link.GetProperty("lot_id").GetString());
        Assert.Equal(a.ToString(), link.GetProperty("component_lot_id").GetString());
        Assert.Equal(HttpStatusCode.Created, bc.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, direct.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, indirect.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingComponent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noComponent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badQuantity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longNotes.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingLot.StatusCode);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.StockLotLinks.IgnoreQueryFilters().AsNoTracking().SingleAsync(l => l.LotId == b));
        Assert.Equal(1.5m, stored.QuantityConsumed);
        Assert.Equal(order, stored.ProductionOrderId);
        Assert.Equal("mixed", stored.Notes);
    }

    [Fact]
    public async Task Lots_AreTenantScoped_AndNeedTheModuleAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("Lot");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("Lot");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var write = await reader.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, lot_number = "X" });
        using var readAllowed = await reader.GetAtAsync($"{Root}/{stock.Lot}");
        using var readDenied = await denied.GetAtAsync(Root);
        using var anonymousRead = await anonymous.GetAtAsync(Root);
        using var foreignShow = await stranger.GetAtAsync($"{Root}/{stock.Lot}");
        using var foreignList = await stranger.GetAtAsync(Root);
        using var foreignBlock = await stranger.PostAsJsonAsync($"{Root}/{stock.Lot}/block", new { reason = "Hostile" });
        using var foreignItem = await stranger.PostAsJsonAsync(Root, new { stock_item_id = stock.ItemA, lot_number = "Y" });

        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readAllowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, foreignBlock.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignItem.StatusCode);
    }

    private static string Iso(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<Guid> CreateLotAsync(HttpClient client, Guid item, string number, object? extra = null)
    {
        var body = new Dictionary<string, object?> { ["stock_item_id"] = item, ["lot_number"] = number };
        if (extra is not null)
        {
            foreach (var property in extra.GetType().GetProperties())
            {
                body[property.Name] = property.GetValue(extra);
            }
        }

        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!);
    }

    private static async Task<List<string>> ListNumbersAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Root + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(l => l.GetProperty("lot_number").GetString()!)];
    }

    private async Task<Guid> AddSupplierAsync(Guid tenant, string name) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Supplier, "IT");
            contact.AssignTenant(tenant);
            contact.SetLegalProfile(null, name, null, null);
            _ = ctx.Contacts.Add(contact);
            _ = await ctx.SaveChangesAsync();
            return contact.Id;
        });

    private async Task<string> AddMemberAsync(Guid tenant, params string[] permissions) =>
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var member = await TestData.AddUserAsync(ctx, $"lot-member-{Guid.NewGuid():N}@api.test", activeTenantId: tenant);
            _ = await TestData.AddMembershipAsync(ctx, tenant, member.Id, TenantRoles.Member, permissions);
            _ = await ctx.SaveChangesAsync();
            return member.Email!;
        });
}
