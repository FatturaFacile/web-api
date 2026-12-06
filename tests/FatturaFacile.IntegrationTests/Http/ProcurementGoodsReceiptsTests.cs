// <copyright file="ProcurementGoodsReceiptsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementReceiptsReturnsTestSupport;

#pragma warning disable IDE0042 // The inspection state is read member by member.

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementGoodsReceiptsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Index_ListsTheLatestReceivedFirstWithTheirLines()
    {
        var world = await factory.SeedProcurementWorldAsync("GrIndex");
        var order = await SeedOrderAsync(world.Tenant);
        var older = await factory.AddInspectionReceiptAsync(world.Tenant, order, false, 5, 4m);
        var newer = await factory.AddInspectionReceiptAsync(world.Tenant, order, true, 1, 6m, 2m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync(GoodsReceiptsRoot);

        Assert.Equal([newer.Receipt.ToString(), older.Receipt.ToString()], data.EnumerateArray().Select(r => r.Id()));
        var first = data[0];
        Assert.Equal((order.ToString(), true, "pending", "0.00"), (first.GetProperty("purchase_order_id").GetString(), first.GetProperty("inspection_required").GetBoolean(), first.GetProperty("inspection_status").GetString(), first.GetProperty("landed_cost_amount").GetString()));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("inspected_at").ValueKind);
        var lines = first.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(2, lines.Count);
        Assert.Equal(["2.0000", "6.0000"], lines.Select(l => l.GetProperty("quantity_accepted").GetString()!).Order(StringComparer.Ordinal));
        Assert.All(lines, l => Assert.Equal(("pending", "0.0000"), (l.GetProperty("inspection_status").GetString(), l.GetProperty("quantity_released").GetString())));
        Assert.Equal("not_required", data[1].GetProperty("lines")[0].GetProperty("inspection_status").GetString());
    }

    [Fact]
    public async Task Index_FiltersByPurchaseOrderAndSupportsTheGridProtocol()
    {
        var world = await factory.SeedProcurementWorldAsync("GrGrid");
        var first = await SeedOrderAsync(world.Tenant);
        var second = await SeedOrderAsync(world.Tenant);
        _ = await factory.AddInspectionReceiptAsync(world.Tenant, first, daysAgo: 3);
        _ = await factory.AddInspectionReceiptAsync(world.Tenant, second, daysAgo: 2);
        _ = await factory.AddInspectionReceiptAsync(world.Tenant, second, inspectionRequired: false, daysAgo: 1);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var filtered = await http.ReadDataAsync($"{GoodsReceiptsRoot}?purchase_order_id={second}");
        var invalid = await http.ReadDataAsync($"{GoodsReceiptsRoot}?purchase_order_id=not-a-guid");
        var paged = await http.ReadDataAsync($"{GoodsReceiptsRoot}?per_page=2&page=2");
        var sorted = await http.ReadDataAsync($"{GoodsReceiptsRoot}?sort_by=received_date&sort_dir=asc");
        var statuses = await http.ReadDataAsync($"{GoodsReceiptsRoot}?grid_values=inspection_status");

        Assert.Equal(2, filtered.GetArrayLength());
        Assert.All(filtered.EnumerateArray(), r => Assert.Equal(second.ToString(), r.GetProperty("purchase_order_id").GetString()));
        Assert.Equal(0, invalid.GetArrayLength());
        Assert.Equal(1, paged.GetArrayLength());
        Assert.Equal(first.ToString(), sorted[0].GetProperty("purchase_order_id").GetString());
        Assert.Equal(["passed", "pending"], statuses.EnumerateArray().Select(v => v.GetProperty("value").GetString()!).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Show_ReturnsTheReceiptWithItsLines()
    {
        var world = await factory.SeedProcurementWorldAsync("GrShow");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order, true, 0, 7m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{GoodsReceiptsRoot}/{seeded.Receipt}");

        Assert.Equal((seeded.Receipt.ToString(), "pending", true), (data.Id(), data.GetProperty("inspection_status").GetString(), data.GetProperty("inspection_required").GetBoolean()));
        Assert.StartsWith("RCV-", data.GetProperty("receipt_number").GetString(), StringComparison.Ordinal);
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal((seeded.Lines[0].ToString(), "7.0000", "5.0000", "pending"), (line.Id(), line.GetProperty("quantity_received").GetString(), line.GetProperty("unit_cost").GetString(), line.GetProperty("inspection_status").GetString()));
    }

    [Fact]
    public async Task Show_OfAnUnknownReceiptIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("GrShow404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{GoodsReceiptsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Inspect_ReleasingEverythingPassesTheLinesAndTheReceipt()
    {
        var world = await factory.SeedProcurementWorldAsync("GrInspect");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order, true, 0, 6m, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection", Results((seeded.Lines[0], 6m, "Fine"), (seeded.Lines[1], 4m, null)), HttpStatusCode.OK);

        Assert.Equal("passed", data.GetProperty("inspection_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("inspected_at").ValueKind);
        Assert.All(data.GetProperty("lines").EnumerateArray(), l => Assert.Equal("passed", l.GetProperty("inspection_status").GetString()));
        var state = await factory.InspectionStateAsync(seeded.Receipt);
        Assert.Equal("passed", state.Status);
        Assert.NotNull(state.InspectedAt);
        Assert.NotNull(state.InspectedBy);
        Assert.Equal(["passed", "passed"], state.Lines.Select(l => l.Status));
        Assert.Equal([4m, 6m], state.Lines.Select(l => l.Released).Order());
    }

    [Fact]
    public async Task Inspect_MixedOutcomesMakeTheReceiptConditional()
    {
        var world = await factory.SeedProcurementWorldAsync("GrMixed");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order, true, 0, 6m, 4m, 2m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection", Results((seeded.Lines[0], 3m, null), (seeded.Lines[1], 4m, null), (seeded.Lines[2], 0m, "Broken")), HttpStatusCode.OK);

        Assert.Equal("conditional", data.GetProperty("inspection_status").GetString());
        var byId = data.GetProperty("lines").EnumerateArray().ToDictionary(l => l.Id(), l => l.GetProperty("inspection_status").GetString());
        Assert.Equal(("partial", "passed", "failed"), (byId[seeded.Lines[0].ToString()], byId[seeded.Lines[1].ToString()], byId[seeded.Lines[2].ToString()]));
    }

    [Fact]
    public async Task Inspect_WhenEveryLineFailedTheReceiptFailed()
    {
        var world = await factory.SeedProcurementWorldAsync("GrFailed");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection", Results((seeded.Lines[0], 0m, null)), HttpStatusCode.OK);

        Assert.Equal("failed", data.GetProperty("inspection_status").GetString());
    }

    [Fact]
    public async Task Inspect_APartialInspectionLeavesTheReceiptPendingUntilTheRestIsInspected()
    {
        var world = await factory.SeedProcurementWorldAsync("GrPending");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order, true, 0, 6m, 4m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await http.PostForDataAsync($"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection", Results((seeded.Lines[0], 6m, null)), HttpStatusCode.OK);
        var second = await http.PostForDataAsync($"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection", Results((seeded.Lines[1], 4m, null)), HttpStatusCode.OK);

        Assert.Equal(("pending", JsonValueKind.Null), (first.GetProperty("inspection_status").GetString(), first.GetProperty("inspected_at").ValueKind));
        Assert.Equal("passed", second.GetProperty("inspection_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, second.GetProperty("inspected_at").ValueKind);
    }

    [Fact]
    public async Task Inspect_OfAReceiptThatNeedsNoInspectionIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("GrNoNeed");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order, inspectionRequired: false);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection", Results((seeded.Lines[0], 1m, null)));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["inspection"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Inspect_RejectsALineOfAnotherReceiptAnAlreadyInspectedLineAndAnExcessQuantity()
    {
        var world = await factory.SeedProcurementWorldAsync("GrRules");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order, true, 0, 6m, 4m);
        var other = await factory.AddInspectionReceiptAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection";

        using var foreign = await http.PostAsJsonAsync(path, Results((other.Lines[0], 1m, null)));
        using var excess = await http.PostAsJsonAsync(path, Results((seeded.Lines[0], 6.0001m, null)));
        _ = await http.PostForDataAsync(path, Results((seeded.Lines[0], 6m, null)), HttpStatusCode.OK);
        using var again = await http.PostAsJsonAsync(path, Results((seeded.Lines[0], 1m, null)));

        Assert.All(new[] { foreign, excess, again }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["results.0.purchase_receipt_line_id"], await foreign.ErrorKeysAsync());
        Assert.Equal(["results.0.quantity_released"], await excess.ErrorKeysAsync());
        Assert.Equal(["results.0.purchase_receipt_line_id"], await again.ErrorKeysAsync());
        var state = await factory.InspectionStateAsync(seeded.Receipt);
        Assert.Equal(1, state.Lines.Count(l => string.Equals(l.Status, "passed", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Inspect_RejectsInvalidBodiesWith422AndInspectsNothing()
    {
        var world = await factory.SeedProcurementWorldAsync("GrBody");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection";
        var line = seeded.Lines[0];

        using var empty = await http.PostAsJsonAsync(path, new { });
        using var none = await http.PostAsJsonAsync(path, new { results = Array.Empty<object>() });
        using var array = await http.PostAsJsonAsync(path, new[] { 1 });
        using var malformed = await http.PostRawBodyAsync(path, "{ not json");
        using var notArray = await http.PostAsJsonAsync(path, new { results = "x" });
        using var missing = await http.PostAsJsonAsync(path, new { results = new object[] { new { } } });
        using var types = await http.PostAsJsonAsync(path, new { results = new object[] { new { purchase_receipt_line_id = "x", quantity_released = "abc", notes = 5 } } });
        using var negative = await http.PostAsJsonAsync(path, new { results = new object[] { new { purchase_receipt_line_id = line, quantity_released = -1 } } });
        using var decimals = await http.PostAsJsonAsync(path, new { results = new object[] { new { purchase_receipt_line_id = line, quantity_released = 1.00001m } } });
        using var longNotes = await http.PostAsJsonAsync(path, new { results = new object[] { new { purchase_receipt_line_id = line, quantity_released = 1, notes = new string('n', 2001) } } });
        using var duplicate = await http.PostAsJsonAsync(path, new { results = new object[] { new { purchase_receipt_line_id = line, quantity_released = 1 }, new { purchase_receipt_line_id = line, quantity_released = 2 } } });

        Assert.All(new[] { empty, none, array, malformed, notArray, missing, types, negative, decimals, longNotes, duplicate }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["results"], await empty.ErrorKeysAsync());
        Assert.Equal(["results"], await none.ErrorKeysAsync());
        Assert.Equal(["results"], await array.ErrorKeysAsync());
        Assert.Equal(["results"], await notArray.ErrorKeysAsync());
        Assert.Equal(["results.0.purchase_receipt_line_id", "results.0.quantity_released"], await missing.ErrorKeysAsync());
        Assert.Equal(["results.0.notes", "results.0.purchase_receipt_line_id", "results.0.quantity_released"], await types.ErrorKeysAsync());
        Assert.Equal(["results.0.quantity_released"], await negative.ErrorKeysAsync());
        Assert.Equal(["results.0.quantity_released"], await decimals.ErrorKeysAsync());
        Assert.Equal(["results.0.notes"], await longNotes.ErrorKeysAsync());
        Assert.Equal(["results.0.purchase_receipt_line_id", "results.1.purchase_receipt_line_id"], await duplicate.ErrorKeysAsync());
        Assert.Equal("pending", (await factory.InspectionStateAsync(seeded.Receipt)).Status);
    }

    [Fact]
    public async Task Inspect_OfAnUnknownReceiptIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("GrInspect404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{GoodsReceiptsRoot}/{Guid.NewGuid()}/inspection", Results((Guid.NewGuid(), 1m, null)));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Inspect_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("GrIdem");
        var order = await SeedOrderAsync(world.Tenant);
        var seeded = await factory.AddInspectionReceiptAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "gr-" + Guid.NewGuid().ToString("N");
        var path = $"{GoodsReceiptsRoot}/{seeded.Receipt}/inspection";

        using var first = await http.PostIdempotentAsync(path, Results((seeded.Lines[0], 10m, null)), key);
        using var replay = await http.PostIdempotentAsync(path, Results((seeded.Lines[0], 10m, null)), key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal("passed", (await factory.InspectionStateAsync(seeded.Receipt)).Status);
    }

    private static object Results(params (Guid Line, decimal Released, string? Notes)[] rows) =>
        new { results = rows.Select(r => new { purchase_receipt_line_id = r.Line, quantity_released = r.Released, notes = r.Notes }).ToArray() };

    private async Task<Guid> SeedOrderAsync(Guid tenant)
    {
        var supplier = await factory.AddSupplierAsync(tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        return await factory.AddProcurementOrderAsync(tenant, supplier, PurchaseOrderStatus.Sent);
    }
}
