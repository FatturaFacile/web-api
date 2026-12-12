// <copyright file="InventoryTerminalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryTerminalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Terminal = InventoryTestSupport.Root + "/terminal";
    private const string Gs1 = "(01)04006381333931(10){0}(17){1}";

    [Fact]
    public async Task Receipt_BooksTheGoodsIntoTheBin_AndCreatesTheLot()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sku = await factory.ItemSkuAsync(stock.ItemA);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);
        var lot = "NEW-" + Guid.NewGuid().ToString("N")[..6];

        using var response = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, bin_code = bin, quantity = 30, lot_number = lot });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.False(data.GetProperty("replayed").GetBoolean());
        Assert.Equal(stock.ItemA.ToString(), data.GetProperty("stock_item_id").GetString());
        Assert.Equal(stock.OtherBin.ToString(), data.GetProperty("warehouse_bin_id").GetString());
        var created = await factory.FindLotAsync(stock.ItemA, lot);
        Assert.NotNull(created);
        Assert.Equal(created.Value.Id.ToString(), data.GetProperty("lot_id").GetString());
        Assert.NotEqual(Guid.Empty.ToString(), data.GetProperty("movement_id").GetString());
        Assert.Equal(30m, await factory.BinItemOnHandAsync(stock.OtherBin, stock.ItemA));
    }

    [Fact]
    public async Task Receipt_ReadsTheLotAndTheExpiryOfAGs1Code()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);
        var exact = "GA" + Guid.NewGuid().ToString("N")[..6];
        var monthEnd = "GB" + Guid.NewGuid().ToString("N")[..6];
        var broken = "GC" + Guid.NewGuid().ToString("N")[..6];

        using var first = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = string.Format(CultureInfo.InvariantCulture, Gs1, exact, "270630"), bin_code = bin, quantity = 5 });
        using var second = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = string.Format(CultureInfo.InvariantCulture, Gs1, monthEnd, "270200"), bin_code = bin, quantity = 5 });
        using var third = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = string.Format(CultureInfo.InvariantCulture, Gs1, broken, "271399"), bin_code = bin, quantity = 5 });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, third.StatusCode);
        Assert.Equal(new DateOnly(2027, 6, 30), (await factory.FindLotAsync(stock.ItemA, exact))!.Value.Expiration);
        Assert.Equal(new DateOnly(2027, 2, 28), (await factory.FindLotAsync(stock.ItemA, monthEnd))!.Value.Expiration);
        Assert.Null((await factory.FindLotAsync(stock.ItemA, broken))!.Value.Expiration);
    }

    [Fact]
    public async Task Receipt_UsesTheLotLabelAndTheShelfLifeOfTheItem()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.SetItemShelfLifeAsync(stock.ItemA, null, 30, 2m, 2m);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);
        var seeded = await factory.LotNumberAsync(stock.Lot);
        var fresh = "SL" + Guid.NewGuid().ToString("N")[..6];
        var before = DateOnly.FromDateTime(DateTime.UtcNow);

        using var byLabel = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = seeded, bin_code = bin, quantity = 4 });
        using var shelfLife = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, bin_code = bin, quantity = 4, lot_number = fresh });
        var after = DateOnly.FromDateTime(DateTime.UtcNow);

        Assert.Equal(stock.Lot.ToString(), (await byLabel.ReadJsonAsync()).GetProperty("data").GetProperty("lot_id").GetString());
        Assert.Equal(HttpStatusCode.OK, shelfLife.StatusCode);
        var expiry = (await factory.FindLotAsync(stock.ItemA, fresh))!.Value.Expiration!.Value;
        Assert.InRange(expiry, before.AddDays(30), after.AddDays(30));
    }

    [Fact]
    public async Task Scan_SentTwice_IsAppliedOnce_AndTheSecondAnswerIsAReplay()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);
        var device = Device();
        var scan = NewScan();
        var body = new { device_id = device, client_scan_id = scan, item_code = sku, bin_code = bin, quantity = 12, lot_number = "REPLAY-1" };

        using var first = await owner.PostAsJsonAsync($"{Terminal}/receipt", body);
        using var second = await owner.PostAsJsonAsync($"{Terminal}/receipt", body);

        var one = (await first.ReadJsonAsync()).GetProperty("data");
        var two = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.False(one.GetProperty("replayed").GetBoolean());
        Assert.True(two.GetProperty("replayed").GetBoolean());
        Assert.Equal(one.GetProperty("movement_id").GetString(), two.GetProperty("movement_id").GetString());
        Assert.Equal(12m, await factory.BinItemOnHandAsync(stock.OtherBin, stock.ItemA));
        Assert.Equal(1, await factory.ScanCountAsync(device));
    }

    [Fact]
    public async Task Receipt_OfASerializedItem_NeedsOneUnitWithItsSerialNumber()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        await factory.TrackItemAsync(stock.ItemB, "serial", null);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemB);

        using var bulk = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, bin_code = bin, quantity = 2, serial_number = "SN-1" });
        using var bare = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, bin_code = bin, quantity = 1 });
        using var single = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, bin_code = bin, quantity = 1, serial_number = "SN-1" });
        using var again = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, bin_code = bin, quantity = 1, serial_number = "SN-1" });
        using var byLabel = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = "SN-1", from_bin_code = bin, to_bin_code = await factory.BinBarcodeAsync(stock.Bin), quantity = 1 });

        Assert.Equal("inventory_terminal_serial_one_by_one", await CodeOfAsync(bulk));
        Assert.Equal("inventory_terminal_serial_one_by_one", await CodeOfAsync(bare));
        Assert.Equal(HttpStatusCode.OK, single.StatusCode);
        Assert.Equal("inventory_serial_number_taken", await CodeOfAsync(again));
        Assert.Equal(HttpStatusCode.OK, byLabel.StatusCode);
        Assert.Equal(1m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemB));
    }

    [Fact]
    public async Task Receipt_OfALotItemWithoutALot_IsRefused_AndAnUntrackedItemNeedsNone()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);

        using var lotItem = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = await factory.ItemSkuAsync(stock.ItemA), bin_code = bin, quantity = 1 });
        using var plain = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = await factory.ItemSkuAsync(stock.ItemB), bin_code = bin, quantity = 3 });

        Assert.Equal("inventory_terminal_lot_required", await CodeOfAsync(lotItem));
        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        var data = (await plain.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, data.GetProperty("lot_id").ValueKind);
        Assert.Equal(3m, await factory.BinItemOnHandAsync(stock.OtherBin, stock.ItemB));
    }

    [Fact]
    public async Task Receipt_RefusesWhatItCannotPlace_AndALostScanLeavesNoTrace()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemB);
        var device = Device();
        var scan = NewScan();

        using var unknownBin = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = device, client_scan_id = scan, item_code = sku, bin_code = "NOWHERE", quantity = 1 });
        using var unknownItem = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = device, client_scan_id = scan, item_code = "NO-SUCH-ITEM", bin_code = bin, quantity = 1 });
        using var noGtin = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = device, client_scan_id = scan, item_code = "(01)09999999999999(10)X", bin_code = bin, quantity = 1 });
        using var binAsItem = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = device, client_scan_id = scan, item_code = bin, bin_code = bin, quantity = 1 });
        var traceAfterRefusals = await factory.ScanCountAsync(device);
        using var fixedScan = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = device, client_scan_id = scan, item_code = sku, bin_code = bin, quantity = 1 });

        Assert.Equal("inventory_terminal_unknown_location", await CodeOfAsync(unknownBin));
        Assert.Equal("inventory_terminal_unknown_item", await CodeOfAsync(unknownItem));
        Assert.Equal("inventory_terminal_unknown_item", await CodeOfAsync(noGtin));
        Assert.Equal("inventory_terminal_unknown_item", await CodeOfAsync(binAsItem));
        Assert.Equal(0, traceAfterRefusals);
        Assert.Equal(HttpStatusCode.OK, fixedScan.StatusCode);
        Assert.False((await fixedScan.ReadJsonAsync()).GetProperty("data").GetProperty("replayed").GetBoolean());
    }

    [Fact]
    public async Task Receipt_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bin = await factory.BinBarcodeAsync(stock.OtherBin);

        using var empty = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { });
        using var broken = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = new string('d', 101), client_scan_id = new string('c', 101), item_code = new string('i', 501), bin_code = new string('b', 101), quantity = 0, lot_number = new string('l', 101), serial_number = new string('s', 101), purchase_receipt_id = Guid.NewGuid() });
        using var typed = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = 1, client_scan_id = 2, item_code = 3, bin_code = 4, quantity = "many", lot_number = 5, expiration_date = "tomorrow", serial_number = 6, purchase_receipt_id = "x" });
        using var okay = await owner.PostAsJsonAsync($"{Terminal}/receipt", new { device_id = Device(), client_scan_id = NewScan(), item_code = await factory.ItemSkuAsync(stock.ItemB), bin_code = bin, quantity = 1, expiration_date = "2030-01-31" });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "item_code", "bin_code", "quantity" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var brokenErrors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "item_code", "bin_code", "quantity", "lot_number", "serial_number", "purchase_receipt_id" })
        {
            Assert.True(brokenErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, okay.StatusCode);
    }

    [Fact]
    public async Task Pick_ConfirmsTheLine_WhenTheScanMatchesIt()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pick = await factory.AddPendingPickAsync(world.Tenant, stock.Warehouse, stock.Bin, stock.ItemA, stock.Lot, 10m);
        var bin = await factory.BinBarcodeAsync(stock.Bin);
        var other = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);
        var lot = await factory.LotNumberAsync(stock.Lot);

        using var response = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = Device(), client_scan_id = NewScan(), pick_line_id = pick.Line, item_code = sku, bin_code = bin, quantity = 10, lot_number = lot, destination_bin_code = other });
        using var closed = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = Device(), client_scan_id = NewScan(), pick_line_id = pick.Line, item_code = sku, bin_code = bin, quantity = 1 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(pick.Line.ToString(), data.GetProperty("pick_line_id").GetString());
        Assert.Equal("picked", data.GetProperty("status").GetString());
        Assert.Equal(Money(10m), data.GetProperty("quantity_picked").GetString());
        Assert.Equal(10m, await factory.BinItemOnHandAsync(stock.OtherBin, stock.ItemA));
        Assert.Equal(490m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemA));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
    }

    [Fact]
    public async Task Pick_RefusesAScanOfAnotherBinItemOrLot()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pick = await factory.AddPendingPickAsync(world.Tenant, stock.Warehouse, stock.Bin, stock.ItemA, stock.Lot, 10m);
        var bin = await factory.BinBarcodeAsync(stock.Bin);
        var other = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);

        using var wrongBin = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = Device(), client_scan_id = NewScan(), pick_line_id = pick.Line, item_code = sku, bin_code = other, quantity = 1 });
        using var wrongItem = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = Device(), client_scan_id = NewScan(), pick_line_id = pick.Line, item_code = await factory.ItemSkuAsync(stock.ItemB), bin_code = bin, quantity = 1 });
        using var wrongLot = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = Device(), client_scan_id = NewScan(), pick_line_id = pick.Line, item_code = sku, bin_code = bin, quantity = 1, lot_number = "OTHER-LOT" });
        using var wrongDestination = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = Device(), client_scan_id = NewScan(), pick_line_id = pick.Line, item_code = sku, bin_code = bin, quantity = 1, destination_bin_code = "NOWHERE" });
        using var unknownLine = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = Device(), client_scan_id = NewScan(), pick_line_id = Guid.NewGuid(), item_code = sku, bin_code = bin, quantity = 1 });
        using var empty = await owner.PostAsJsonAsync($"{Terminal}/pick", new { });
        using var negative = await owner.PostAsJsonAsync($"{Terminal}/pick", new { device_id = new string('d', 101), client_scan_id = new string('c', 101), pick_line_id = pick.Line, item_code = sku, bin_code = bin, quantity = -1, lot_number = new string('l', 101), destination_bin_code = new string('b', 101) });

        Assert.Equal("inventory_terminal_wrong_bin", await CodeOfAsync(wrongBin));
        Assert.Equal("inventory_terminal_wrong_item", await CodeOfAsync(wrongItem));
        Assert.Equal("inventory_terminal_wrong_lot", await CodeOfAsync(wrongLot));
        Assert.Equal("inventory_terminal_unknown_location", await CodeOfAsync(wrongDestination));
        Assert.True((await unknownLine.ReadJsonAsync()).GetProperty("errors").TryGetProperty("pick_line_id", out _));
        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "pick_line_id", "item_code", "bin_code", "quantity" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var negativeErrors = (await negative.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "quantity", "lot_number", "destination_bin_code" })
        {
            Assert.True(negativeErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Transfer_MovesTheStockBetweenTwoBins()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var from = await factory.BinBarcodeAsync(stock.Bin);
        var to = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);
        var lot = await factory.LotNumberAsync(stock.Lot);
        var quarantine = await factory.AddZoneBinAsync(world.Tenant, stock.Warehouse, "quarantine");

        using var moved = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, from_bin_code = from, to_bin_code = to, quantity = 25, lot_number = lot });
        using var byLabel = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = lot, from_bin_code = from, to_bin_code = to, quantity = 5 });
        await factory.QuarantineTransferLotAsync(stock.Lot);
        using var restricted = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, from_bin_code = from, to_bin_code = to, quantity = 1, lot_number = lot });
        using var isolated = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, from_bin_code = from, to_bin_code = await factory.BinBarcodeAsync(quarantine), quantity = 2, lot_number = lot });

        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.True((await moved.ReadJsonAsync()).GetProperty("data").TryGetProperty("movement_id", out _));
        Assert.Equal(HttpStatusCode.OK, byLabel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, restricted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, isolated.StatusCode);
        Assert.Equal(30m, await factory.BinItemOnHandAsync(stock.OtherBin, stock.ItemA));
        Assert.Equal(2m, await factory.BinItemOnHandAsync(quarantine, stock.ItemA));
        Assert.Equal(468m, await factory.BinItemOnHandAsync(stock.Bin, stock.ItemA));
    }

    [Fact]
    public async Task Transfer_RefusesWhatItCannotMove()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var from = await factory.BinBarcodeAsync(stock.Bin);
        var to = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);
        var lot = await factory.LotNumberAsync(stock.Lot);

        using var tooMuch = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, from_bin_code = from, to_bin_code = to, quantity = 9999, lot_number = lot });
        using var unknownLot = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, from_bin_code = from, to_bin_code = to, quantity = 1, lot_number = "NO-LOT" });
        using var unknownFrom = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, from_bin_code = "NOWHERE", to_bin_code = to, quantity = 1, lot_number = lot });
        using var unknownTo = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = Device(), client_scan_id = NewScan(), item_code = sku, from_bin_code = from, to_bin_code = "NOWHERE", quantity = 1, lot_number = lot });
        using var empty = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { });
        using var broken = await owner.PostAsJsonAsync($"{Terminal}/transfer", new { device_id = new string('d', 101), client_scan_id = new string('c', 101), item_code = new string('i', 501), from_bin_code = new string('f', 101), to_bin_code = new string('t', 101), quantity = 0, lot_number = new string('l', 101) });

        Assert.Equal("insufficient_stock", await CodeOfAsync(tooMuch));
        Assert.Equal("inventory_terminal_unknown_lot", await CodeOfAsync(unknownLot));
        Assert.Equal("inventory_terminal_unknown_location", await CodeOfAsync(unknownFrom));
        Assert.Equal("inventory_terminal_unknown_location", await CodeOfAsync(unknownTo));
        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "item_code", "from_bin_code", "to_bin_code", "quantity" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var brokenErrors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "item_code", "from_bin_code", "to_bin_code", "quantity", "lot_number" })
        {
            Assert.True(brokenErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Count_RecordsTheQuantity_AddingALineForGoodsFoundWhereNoneWereExpected()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (session, line) = await OpenAsync(owner, stock.Warehouse, isBlind: false);
        var (blindSession, _) = await OpenAsync(owner, stock.Warehouse, isBlind: true);
        var bin = await factory.BinBarcodeAsync(stock.Bin);
        var other = await factory.BinBarcodeAsync(stock.OtherBin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);
        var lot = await factory.LotNumberAsync(stock.Lot);

        using var found = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = session, item_code = sku, bin_code = bin, quantity = 480, lot_number = lot });
        using var extra = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = session, item_code = lot, bin_code = other, quantity = 7 });
        using var again = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = session, item_code = lot, bin_code = other, quantity = 9 });
        using var blind = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = blindSession, item_code = sku, bin_code = bin, quantity = 500, lot_number = lot });

        var foundData = (await found.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(line, foundData.GetProperty("count_line_id").GetString());
        Assert.Equal(Money(-20m), foundData.GetProperty("discrepancy_quantity").GetString());
        var extraData = (await extra.ReadJsonAsync()).GetProperty("data");
        Assert.NotEqual(line, extraData.GetProperty("count_line_id").GetString());
        Assert.Equal(Money(7m), extraData.GetProperty("discrepancy_quantity").GetString());
        var againData = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(extraData.GetProperty("count_line_id").GetString(), againData.GetProperty("count_line_id").GetString());
        Assert.Equal(JsonValueKind.Null, (await blind.ReadJsonAsync()).GetProperty("data").GetProperty("discrepancy_quantity").ValueKind);
    }

    [Fact]
    public async Task Count_RefusesAClosedSessionAndUnknownCodes()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (session, _) = await OpenAsync(owner, stock.Warehouse, isBlind: false);
        var (closed, _) = await OpenAsync(owner, stock.Warehouse, isBlind: false);
        using var cancelled = await owner.PostAsync($"{InventoryCountScenario.Root}/{closed}/cancel", content: null);
        var bin = await factory.BinBarcodeAsync(stock.Bin);
        var sku = await factory.ItemSkuAsync(stock.ItemA);

        using var onClosed = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = closed, item_code = sku, bin_code = bin, quantity = 1, lot_number = "x" });
        using var unknownLot = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = session, item_code = sku, bin_code = bin, quantity = 1, lot_number = "NO-LOT" });
        using var unknownBin = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = session, item_code = sku, bin_code = "NOWHERE", quantity = 1, lot_number = await factory.LotNumberAsync(stock.Lot) });
        using var unknownSession = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = Device(), client_scan_id = NewScan(), session_id = Guid.NewGuid(), item_code = sku, bin_code = bin, quantity = 1 });
        using var empty = await owner.PostAsJsonAsync($"{Terminal}/count", new { });
        using var broken = await owner.PostAsJsonAsync($"{Terminal}/count", new { device_id = new string('d', 101), client_scan_id = new string('c', 101), session_id = session, item_code = new string('i', 501), bin_code = new string('b', 101), quantity = -1, lot_number = new string('l', 101) });

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("inventory_terminal_session_closed", await CodeOfAsync(onClosed));
        Assert.Equal("inventory_terminal_unknown_lot", await CodeOfAsync(unknownLot));
        Assert.Equal("inventory_terminal_unknown_location", await CodeOfAsync(unknownBin));
        Assert.True((await unknownSession.ReadJsonAsync()).GetProperty("errors").TryGetProperty("session_id", out _));
        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "session_id", "item_code", "bin_code", "quantity" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var brokenErrors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "device_id", "client_scan_id", "item_code", "bin_code", "quantity", "lot_number" })
        {
            Assert.True(brokenErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Terminal_NeedsTheWriteAccessOfTheModule()
    {
        var world = await factory.SeedInventoryWorldAsync("Term");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var body = new { device_id = Device(), client_scan_id = NewScan(), item_code = await factory.ItemSkuAsync(stock.ItemB), bin_code = await factory.BinBarcodeAsync(stock.Bin), quantity = 1 };

        using var asReader = await reader.PostAsJsonAsync($"{Terminal}/receipt", body);
        using var asDenied = await denied.PostAsJsonAsync($"{Terminal}/receipt", body);
        using var asAnonymous = await anonymous.PostAsJsonAsync($"{Terminal}/receipt", body);

        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, asAnonymous.StatusCode);
    }

    private static async Task<(string Id, string LineId)> OpenAsync(HttpClient client, Guid warehouse, bool isBlind)
    {
        using var created = await client.PostAsJsonAsync(InventoryCountScenario.Root, new { warehouse_id = warehouse, scheduled_date = InventoryCountScenario.Today, count_type = "full_physical", is_blind = isBlind });
        _ = created.EnsureSuccessStatusCode();
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        return (data.GetProperty("id").GetString()!, data.GetProperty("lines")[0].GetProperty("id").GetString()!);
    }

    private static string NewScan() => "scan-" + Guid.NewGuid().ToString("N");

    private static string Device() => "TERM-" + Guid.NewGuid().ToString("N")[..8];

    private static async Task<string> CodeOfAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("code").GetString()!;

    private static string Money(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);
}
