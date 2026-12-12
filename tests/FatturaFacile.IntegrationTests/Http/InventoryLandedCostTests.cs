// <copyright file="InventoryLandedCostTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryLandedCostTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryLandedCostSupport.Root;

    private static string Today => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public async Task Preview_SplitsTheCostByEveryKey_ToTheCent()
    {
        var s = await factory.SeedLandedCostAsync("LcPreview");
        using var client = await factory.CreateBearerClientAsync(s.World.OwnerEmail);

        using var quantity = await client.PostAsJsonAsync($"{Root}/preview", Body([s.ReceiptA, s.ReceiptB]));
        using var value = await client.PostAsJsonAsync($"{Root}/preview", Body([s.ReceiptA, s.ReceiptB], "value", 100.01m));
        using var weight = await client.PostAsJsonAsync($"{Root}/preview", Body([s.ReceiptA], "weight"));
        using var volume = await client.PostAsJsonAsync($"{Root}/preview", Body([s.ReceiptA], "volume", 50m));
        using var missing = await client.PostAsJsonAsync($"{Root}/preview", Body([s.ReceiptA, s.ReceiptB], "weight"));

        var q = await quantity.DataAsync();
        var shares = q.GetProperty("allocations").EnumerateArray().ToList();
        Assert.Equal(2, shares.Count);
        Assert.Equal((25m, 10m, 15m, 0m, "weighted_average"), (shares[0].GetProperty("allocated_amount").GetDecimal(), shares[0].GetProperty("to_cogs_amount").GetDecimal(), shares[0].GetProperty("to_inventory_amount").GetDecimal(), shares[0].GetProperty("to_variance_amount").GetDecimal(), shares[0].GetProperty("valuation_method").GetString()));
        Assert.Equal((75m, 0m, 0m, 75m, "standard_cost"), (shares[1].GetProperty("allocated_amount").GetDecimal(), shares[1].GetProperty("to_cogs_amount").GetDecimal(), shares[1].GetProperty("to_inventory_amount").GetDecimal(), shares[1].GetProperty("to_variance_amount").GetDecimal(), shares[1].GetProperty("valuation_method").GetString()));
        Assert.Equal((100m, 0m), (q.GetProperty("totals").GetProperty("allocated").GetDecimal(), q.GetProperty("totals").GetProperty("difference").GetDecimal()));
        var byValue = (await value.DataAsync()).GetProperty("allocations").EnumerateArray().Select(a => a.GetProperty("allocated_amount").GetDecimal()).ToList();
        Assert.Equal([40m, 60.01m], byValue);
        Assert.Equal(100m, (await weight.DataAsync()).GetProperty("allocations")[0].GetProperty("allocated_amount").GetDecimal());
        Assert.Equal(50m, (await volume.DataAsync()).GetProperty("allocations")[0].GetProperty("allocated_amount").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        (await missing.ReadJsonAsync()).AssertErrors("allocation_key");
    }

    [Fact]
    public async Task Store_CreatesNumberedDrafts_ShowsTheLivePreview_AndTheListFilters()
    {
        var s = await factory.SeedLandedCostAsync("LcStore");
        using var client = await factory.CreateBearerClientAsync(s.World.OwnerEmail);

        using var first = await client.PostAsJsonAsync(Root, Body([s.ReceiptA, s.ReceiptB]));
        using var second = await client.PostAsJsonAsync(Root, new { document_date = Today, cost_type = "customs_duty", allocation_key = "value", currency = "EUR", exchange_rate = 2, total_amount = 10, purchase_order_ids = new[] { s.Order }, supplier_invoice_id = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var one = await first.DataAsync();
        var year = DateTime.UtcNow.Year;
        Assert.Equal((Number(year, 1), "draft", "CHF", 2, 2), (one.GetProperty("number").GetString(), one.GetProperty("status").GetString(), one.GetProperty("currency").GetString(), one.GetProperty("receipts").GetArrayLength(), one.GetProperty("allocations").GetArrayLength()));
        var two = await second.DataAsync();
        Assert.Equal((Number(year, 2), 2m, 2), (two.GetProperty("number").GetString(), two.GetProperty("exchange_rate").GetDecimal(), two.GetProperty("receipts").GetArrayLength()));
        Assert.Equal(20m, two.GetProperty("allocations").EnumerateArray().Sum(a => a.GetProperty("allocated_amount").GetDecimal()));
        Assert.NotNull(one.GetProperty("receipts")[0].GetProperty("receipt_number").GetString());

        var id = one.GetProperty("id").GetString();
        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");
        Assert.Equal(2, (await show.DataAsync()).GetProperty("allocations").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        Assert.Equal(2, await CountAsync(client, string.Empty));
        Assert.Equal(2, await CountAsync(client, "?status=draft"));
        Assert.Equal(0, await CountAsync(client, "?status=applied"));
        Assert.Equal(2, await CountAsync(client, $"?receipt_id={s.ReceiptA}"));
        Assert.Equal(0, await CountAsync(client, $"?receipt_id={Guid.NewGuid()}"));
        Assert.Equal(2, await CountAsync(client, $"?from={Today}&to={Today}"));
        Assert.Equal(0, await CountAsync(client, "?from=2999-01-01"));
        using var values = await client.GetAtAsync($"{Root}?grid_values=status");
        using var invalid = await client.GetAtAsync($"{Root}?status=lost&receipt_id=x&from=1&to=2");
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("status", "receipt_id", "from", "to");
    }

    [Fact]
    public async Task Store_RefusesInvalidBodies_AndReceiptsWithoutLayers()
    {
        var s = await factory.SeedLandedCostAsync("LcInvalid");
        using var client = await factory.CreateBearerClientAsync(s.World.OwnerEmail);
        var supplier = await factory.AddSupplierAsync(s.World.Tenant, "LCX-" + Guid.NewGuid().ToString("N")[..6]);
        var bare = await factory.AddOrderAsync(s.World.Tenant, supplier, "PO-BARE-" + Guid.NewGuid().ToString("N")[..6]);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new { document_date = Today, cost_type = "gold", allocation_key = "colour", currency = "EU", exchange_rate = 0, total_amount = 1.234m, receipt_ids = new[] { "nope", s.ReceiptA.ToString(), s.ReceiptA.ToString() }, notes = new string('n', 2001) });
        using var typed = await client.PostAsJsonAsync(Root, new { document_date = "x", cost_type = 1, total_amount = "lots", receipt_ids = "one" });
        using var tooBig = await client.PostAsJsonAsync(Root, Body([s.ReceiptA], amount: 1_000_000_000_000m));
        using var unknownReceipt = await client.PostAsJsonAsync(Root, Body([Guid.NewGuid()]));
        using var unknownOrder = await client.PostAsJsonAsync(Root, new { document_date = Today, cost_type = "freight", allocation_key = "value", currency = "CHF", total_amount = 5, purchase_order_ids = new[] { Guid.NewGuid() } });
        using var orderWithoutReceipts = await client.PostAsJsonAsync(Root, new { document_date = Today, cost_type = "freight", allocation_key = "value", currency = "CHF", total_amount = 5, purchase_order_ids = new[] { bare.Id } });
        var receiptWithoutLayers = await factory.AddReceiptHeaderAsync(s.World.Tenant, bare.Id);
        using var noLayers = await client.PostAsJsonAsync(Root, Body([receiptWithoutLayers]));

        (await empty.ReadJsonAsync()).AssertErrors("document_date", "cost_type", "allocation_key", "currency", "total_amount", "receipt_ids", "purchase_order_ids");
        (await invalid.ReadJsonAsync()).AssertErrors("cost_type", "allocation_key", "currency", "exchange_rate", "total_amount", "receipt_ids.0", "receipt_ids.2", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooBig.StatusCode);
        (await unknownReceipt.ReadJsonAsync()).AssertErrors("receipt_ids.0");
        (await unknownOrder.ReadJsonAsync()).AssertErrors("purchase_order_ids.0");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, orderWithoutReceipts.StatusCode);
        (await orderWithoutReceipts.ReadJsonAsync()).AssertErrors("purchase_order_ids");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLayers.StatusCode);
        (await noLayers.ReadJsonAsync()).AssertErrors("receipt_ids");
    }

    [Fact]
    public async Task Apply_RaisesTheLayersAndTheAverageCost_BooksTheEntry_AndReverseUndoesIt()
    {
        var s = await factory.SeedLandedCostAsync("LcApply");
        using var client = await factory.CreateBearerClientAsync(s.World.OwnerEmail);
        using var created = await client.PostAsJsonAsync(Root, Body([s.ReceiptA, s.ReceiptB]));
        var id = (await created.DataAsync()).GetProperty("id").GetString();

        using var applied = await client.PostAsJsonAsync($"{Root}/{id}/apply", new { });
        using var again = await client.PostAsJsonAsync($"{Root}/{id}/apply", new { });

        Assert.Equal(HttpStatusCode.OK, applied.StatusCode);
        var document = await applied.DataAsync();
        Assert.Equal("applied", document.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, document.GetProperty("journal_entry_id").ValueKind);
        var revaluation = document.GetProperty("revaluation");
        Assert.Equal((15m, 10m, 75m), (revaluation.GetProperty("total_inventory_delta").GetDecimal(), revaluation.GetProperty("total_cogs_delta").GetDecimal(), revaluation.GetProperty("total_variance_delta").GetDecimal()));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(4.5m, await factory.AverageCostAsync(s.Stock.ItemA));

        using var layers = await client.GetAtAsync($"{InventoryTestSupport.Root}/valuation/cost-layers?item_id={s.Stock.ItemA}");
        var layer = (await layers.DataAsync())[0];
        Assert.Equal((2.5m, 4.5m), (layer.GetProperty("landed_cost_unit").GetDecimal(), layer.GetProperty("effective_unit_cost").GetDecimal()));

        using var noReason = await client.PostAsJsonAsync($"{Root}/{id}/reverse", new { reason = "ab" });
        using var noBody = await client.PostAsync($"{Root}/{id}/reverse", null);
        using var reversed = await client.PostAsJsonAsync($"{Root}/{id}/reverse", new { reason = "Wrong freight invoice" });
        using var reversedAgain = await client.PostAsJsonAsync($"{Root}/{id}/reverse", new { reason = "Wrong freight invoice" });
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reversed.StatusCode);
        var reversal = await reversed.DataAsync();
        Assert.Equal((Number(DateTime.UtcNow.Year, 1) + "-R", -100m, "applied", id), (reversal.GetProperty("number").GetString(), reversal.GetProperty("total_amount").GetDecimal(), reversal.GetProperty("status").GetString(), reversal.GetProperty("reversal_of_id").GetString()));
        Assert.Equal(-15m, reversal.GetProperty("revaluation").GetProperty("total_inventory_delta").GetDecimal());
        Assert.Equal(HttpStatusCode.Conflict, reversedAgain.StatusCode);
        Assert.Equal(2m, await factory.AverageCostAsync(s.Stock.ItemA));

        using var original = await client.GetAtAsync($"{Root}/{id}");
        var shown = await original.DataAsync();
        Assert.Equal(("reversed", "Wrong freight invoice"), (shown.GetProperty("status").GetString(), shown.GetProperty("reversal_reason").GetString()));
        using var layersAfter = await client.GetAtAsync($"{InventoryTestSupport.Root}/valuation/cost-layers?item_id={s.Stock.ItemA}");
        Assert.Equal(0m, (await layersAfter.DataAsync())[0].GetProperty("landed_cost_unit").GetDecimal());

        var reversalId = reversal.GetProperty("id").GetString();
        using var reverseReversal = await client.PostAsJsonAsync($"{Root}/{reversalId}/reverse", new { reason = "Again" });
        using var draft = await client.PostAsJsonAsync(Root, Body([s.ReceiptA]));
        var draftId = (await draft.DataAsync()).GetProperty("id").GetString();
        using var reverseDraft = await client.PostAsJsonAsync($"{Root}/{draftId}/reverse", new { reason = "Draft" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/apply", new { });
        using var unknownReverse = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/reverse", new { reason = "None" });
        Assert.Equal(HttpStatusCode.Conflict, reverseReversal.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, reverseDraft.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReverse.StatusCode);
    }

    [Fact]
    public async Task Apply_RefusesADateInAClosedInventoryPeriod_AndAMissingFiscalPeriod()
    {
        var s = await factory.SeedLandedCostAsync("LcClosed");
        using var client = await factory.CreateBearerClientAsync(s.World.OwnerEmail);
        var closedDay = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-2));
        await factory.CloseInventoryPeriodAsync(s.World.Tenant, s.Stock.Warehouse, closedDay);
        using var closed = await client.PostAsJsonAsync(Root, Body([s.ReceiptA], date: closedDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        using var noPeriod = await client.PostAsJsonAsync(Root, Body([s.ReceiptA], date: "1999-01-15"));

        using var closedApply = await client.PostAsJsonAsync($"{Root}/{(await closed.DataAsync()).GetProperty("id").GetString()}/apply", new { });
        using var noPeriodApply = await client.PostAsJsonAsync($"{Root}/{(await noPeriod.DataAsync()).GetProperty("id").GetString()}/apply", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, closedApply.StatusCode);
        (await closedApply.ReadJsonAsync()).AssertErrors("document_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noPeriodApply.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsTheModule_AndTheValuationPermissionToWrite()
    {
        var s = await factory.SeedLandedCostAsync("LcAccess");
        var writer = await factory.AddWriterAsync(s.World.Tenant);
        using var owner = await factory.CreateBearerClientAsync(s.World.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(s.World.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(s.World.DeniedEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var created = await owner.PostAsJsonAsync(Root, Body([s.ReceiptA]));
        var id = (await created.DataAsync()).GetProperty("id").GetString();

        using var readerList = await reader.GetAtAsync(Root);
        using var readerStore = await reader.PostAsJsonAsync(Root, Body([s.ReceiptA]));
        using var deniedList = await denied.GetAtAsync(Root);
        using var memberStore = await member.PostAsJsonAsync(Root, Body([s.ReceiptA]));
        using var memberApply = await member.PostAsJsonAsync($"{Root}/{id}/apply", new { });
        using var memberReverse = await member.PostAsJsonAsync($"{Root}/{id}/reverse", new { reason = "Nope" });
        using var memberPreview = await member.PostAsJsonAsync($"{Root}/preview", Body([s.ReceiptA]));

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberApply.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReverse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, memberPreview.StatusCode);
    }

    private static object Body(Guid[] receipts, string key = "quantity", decimal amount = 100m, string? date = null) => new
    {
        document_date = date ?? Today,
        cost_type = "freight",
        allocation_key = key,
        currency = "chf",
        total_amount = amount,
        receipt_ids = receipts,
        notes = "Sea freight",
    };

    private static string Number(int year, int sequence) => string.Create(CultureInfo.InvariantCulture, $"LC-{year}-{sequence:D5}");

    private static async Task<int> CountAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Root + query);
        return (await response.DataAsync()).GetArrayLength();
    }
}
