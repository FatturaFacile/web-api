// <copyright file="RmaEngineSettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The financial settlement of an inspected return of the RMA engine: preview, credit note, replacement, store credit and bank refund.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class RmaEngineSettlementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Preview_ComputesTheRefundNetOfTheRestockingFeeAndTheClawback()
    {
        var (world, warehouse) = await WorldAsync("EngPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        using var created = await client.PostAsJsonAsync(EngineRmas, new
        {
            customer_id = world.Customer,
            return_channel = "portal",
            source_type = "invoice",
            source_id = sale.Invoice,
            lines = new[] { new { source_line_id = sale.Item, requested_qty = 2, return_reason_code = "customer_remorse" } },
        });
        var rma = (await created.ReadJsonAsync()).GetProperty("data").Clone();
        var id = rma.Id();
        var line = rma.EngineLineIds()[0];
        using var early = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settlement/preview", new { });
        _ = await client.DoEngineAsync(id, "approve", new { warehouse_id = warehouse, generate_label = false });
        _ = await client.DoEngineAsync(id, "receive-inspect", new { lines = new[] { new { line_id = line, disposition = "restock_sellable" } } });

        using var noResolution = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settlement/preview", new { });
        using var foreign = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settlement/preview", new { resolutions = new[] { new { line_id = Guid.NewGuid(), financial_resolution = "reject_no_refund" } } });
        using var invalid = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settlement/preview", new { resolutions = new[] { new { line_id = line, financial_resolution = "gift", restocking_fee_percent = 101 } } });
        using var response = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settlement/preview", new { resolutions = new[] { new { line_id = line, financial_resolution = "credit_note_refund", restocking_fee_percent = 10 } } });
        var plan = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(("status", "rma_engine_settle_not_inspected"), (string.Join(',', await early.ErrorKeysAsync()), await early.ProblemCodeAsync()));
        Assert.Equal(("resolutions", "rma_engine_settle_resolution_required"), (string.Join(',', await noResolution.ErrorKeysAsync()), await noResolution.ProblemCodeAsync()));
        Assert.Equal("rma_engine_settle_line_not_of_rma", await foreign.ProblemCodeAsync());
        Assert.Equal(["resolutions.0.financial_resolution", "resolutions.0.restocking_fee_percent"], await invalid.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var row = plan.GetProperty("lines")[0];
        Assert.Equal((2m, 180m, 18m, 162m, 22m, 35.64m, 197.64m), (row.GetProperty("quantity").AsDecimal(), row.GetProperty("base_amount").AsDecimal(), row.GetProperty("restocking_fee_amount").AsDecimal(), row.GetProperty("net_refund_amount").AsDecimal(), row.GetProperty("tax_rate").AsDecimal(), row.GetProperty("vat_amount").AsDecimal(), row.GetProperty("gross_refund_amount").AsDecimal()));
        Assert.Equal((197.64m, 0m, 180m), (plan.GetProperty("totals").GetProperty("credit_note_gross").AsDecimal(), plan.GetProperty("totals").GetProperty("store_credit_gross").AsDecimal(), plan.GetProperty("totals").GetProperty("revenue_base").AsDecimal()));
        Assert.Equal(("TD04", false, true, 0.6m), (plan.GetProperty("fiscal").GetProperty("document_type").GetString(), plan.GetProperty("fiscal").GetProperty("art26_one_year_exceeded").GetBoolean(), plan.GetProperty("fiscal").GetProperty("vat_recoverable").GetBoolean(), plan.GetProperty("clawbacks").GetProperty("ratio").AsDecimal()));
    }

    [Fact]
    public async Task Settlement_IssuesTheCreditNoteAndClosesTheReturn()
    {
        var (world, warehouse) = await WorldAsync("EngSettle");
        var writer = await factory.AddEngineWriterAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lines) = await OpenInspectedAsync(client, world, warehouse, 5, 2, "customer_remorse");
        using var writerClient = await factory.CreateBearerClientAsync(writer);
        var body = new { resolutions = new[] { new { line_id = lines[0], financial_resolution = "credit_note_refund", restocking_fee_percent = 10 }, new { line_id = lines[1], financial_resolution = "reject_no_refund", restocking_fee_percent = 0 } } };

        using var forbidden = await writerClient.PostAsJsonAsync($"{EngineRmas}/{id}/settle", body);
        using var bankWithoutIban = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settle", new { body.resolutions, refund_method = "bank_transfer" });
        using var badMethod = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settle", new { refund_method = "cash" });
        var settled = await client.DoEngineAsync(id, "settle", new { body.resolutions, refund_method = "bank_transfer", refund_iban = "IT60X0542811101000000123456" });
        using var again = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settle", body);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(("refund_iban", "rma_engine_settle_iban_required"), (string.Join(',', await bankWithoutIban.ErrorKeysAsync()), await bankWithoutIban.ProblemCodeAsync()));
        Assert.Equal(["refund_method"], await badMethod.ErrorKeysAsync());
        Assert.Equal(("settled", 98.82m), (settled.GetProperty("status").GetString(), settled.GetProperty("total_refund_amount").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, settled.GetProperty("settled_at").ValueKind);
        var first = settled.GetProperty("lines")[0];
        Assert.Equal(("credit_note_refund", 10m, 9m, 81m), (first.GetProperty("financial_resolution").GetString(), first.GetProperty("restocking_fee_percent").AsDecimal(), first.GetProperty("restocking_fee_amount").AsDecimal(), first.GetProperty("net_refund_amount").AsDecimal()));
        Assert.Equal("reject_no_refund", settled.GetProperty("lines")[1].GetProperty("financial_resolution").GetString());
        var documents = settled.GetProperty("documents").EnumerateArray().ToList();
        var note = documents.Single(d => string.Equals(d.GetProperty("document_type").GetString(), "credit_note", StringComparison.Ordinal));
        Assert.Equal((81m, "TD04"), (note.GetProperty("amount").AsDecimal(), note.GetProperty("meta").GetProperty("document_type").GetString()));
        var refund = documents.Single(d => string.Equals(d.GetProperty("document_type").GetString(), "refund_payment", StringComparison.Ordinal));
        Assert.Equal(("IT60X0542811101000000123456", "sepa_pain_001_it", 98.82m), (refund.GetProperty("meta").GetProperty("iban").GetString(), refund.GetProperty("meta").GetProperty("format").GetString(), refund.GetProperty("amount").AsDecimal()));
        Assert.Equal(0.3m, settled.GetProperty("settlement_summary").GetProperty("clawbacks").GetProperty("ratio").AsDecimal());
        Assert.Equal(["inspected", "settled"], [.. settled.GetProperty("history").EnumerateArray().Skip(3).Select(h => h.GetProperty("to_status").GetString()!)]);
        Assert.Equal(("status", "rma_engine_settle_not_inspected"), (string.Join(',', await again.ErrorKeysAsync()), await again.ProblemCodeAsync()));
        using var credit = await client.GetAtAsync($"/api/v1/sales/invoices/{note.GetProperty("document_id").GetString()}");
        Assert.Equal(HttpStatusCode.OK, credit.StatusCode);
    }

    [Fact]
    public async Task Settlement_OfAnOldCommercialReturnIsIssuedWithoutVatRecovery()
    {
        var (world, warehouse) = await WorldAsync("EngArt26");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, lines) = await OpenInspectedAsync(client, world, warehouse, 400, 1, "customer_remorse", overrideWindow: true);
        var body = new { resolutions = new[] { new { line_id = lines[0], financial_resolution = "credit_note_refund", restocking_fee_percent = 0 } } };

        using var preview = await client.PostAsJsonAsync($"{EngineRmas}/{id}/settlement/preview", body);
        var plan = (await preview.ReadJsonAsync()).GetProperty("data");
        var settled = await client.DoEngineAsync(id, "settle", body);

        var fiscal = plan.GetProperty("fiscal");
        Assert.Equal((true, false, "N2.2", "IT_ART26_OVER_ONE_YEAR_N2_2"), (fiscal.GetProperty("art26_one_year_exceeded").GetBoolean(), fiscal.GetProperty("vat_recoverable").GetBoolean(), fiscal.GetProperty("natura").GetString(), fiscal.GetProperty("warning_code").GetString()));
        Assert.NotEqual(JsonValueKind.Null, fiscal.GetProperty("warning_message").ValueKind);
        Assert.Equal((0m, 90m, "N2.2"), (plan.GetProperty("lines")[0].GetProperty("vat_amount").AsDecimal(), plan.GetProperty("totals").GetProperty("credit_note_gross").AsDecimal(), plan.GetProperty("lines")[0].GetProperty("natura").GetString()));
        Assert.Equal(("settled", 90m), (settled.GetProperty("status").GetString(), settled.GetProperty("total_refund_amount").AsDecimal()));
    }

    [Fact]
    public async Task Settlement_ShipsAZeroChargeReplacementOrCreditsTheCustomerWithStoreCredit()
    {
        var (world, warehouse) = await WorldAsync("EngReplace");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (replaced, replacedLines) = await OpenInspectedAsync(client, world, warehouse, 5, 1, "defective");
        var (credited, creditedLines) = await OpenInspectedAsync(client, world, warehouse, 5, 1, "defective");
        var (deferred, deferredLines) = await OpenInspectedAsync(client, world, warehouse, 5, 1, "defective");

        using var unknownProduct = await client.PostAsJsonAsync($"{EngineRmas}/{replaced}/settle", new { resolutions = new[] { new { line_id = replacedLines[0], financial_resolution = "replacement_shipment", replacement_product_id = Guid.NewGuid() } } });
        var replacement = await client.DoEngineAsync(replaced, "settle", new { resolutions = new[] { new { line_id = replacedLines[0], financial_resolution = "replacement_shipment" } } });
        var storeCredit = await client.DoEngineAsync(credited, "settle", new { resolutions = new[] { new { line_id = creditedLines[0], financial_resolution = "store_credit_gift_card" } } });
        var pending = await client.DoEngineAsync(deferred, "settle", new { resolutions = new[] { new { line_id = deferredLines[0], financial_resolution = "credit_note_refund" } }, issue_credit_note_now = false });

        Assert.Equal(("rma_engine_settle_replacement_unknown", HttpStatusCode.UnprocessableEntity), (await unknownProduct.ProblemCodeAsync(), unknownProduct.StatusCode));
        Assert.Equal(("settled", 0m), (replacement.GetProperty("status").GetString(), replacement.GetProperty("total_refund_amount").AsDecimal()));
        var order = replacement.GetProperty("documents").EnumerateArray().Single(d => string.Equals(d.GetProperty("document_type").GetString(), "replacement_order", StringComparison.Ordinal));
        Assert.Equal((0m, JsonValueKind.String), (order.GetProperty("amount").AsDecimal(), order.GetProperty("document_id").ValueKind));
        Assert.Equal(("settled", 109.8m), (storeCredit.GetProperty("status").GetString(), storeCredit.GetProperty("total_refund_amount").AsDecimal()));
        Assert.Equal(109.8m, storeCredit.GetProperty("documents").EnumerateArray().Single(d => string.Equals(d.GetProperty("document_type").GetString(), "gift_card_transaction", StringComparison.Ordinal)).GetProperty("amount").AsDecimal());
        Assert.True(pending.GetProperty("settlement_summary").GetProperty("credit_note_pending").GetBoolean());
        Assert.DoesNotContain(pending.GetProperty("documents").EnumerateArray(), d => string.Equals(d.GetProperty("document_type").GetString(), "credit_note", StringComparison.Ordinal));
        using var orderResponse = await client.GetAtAsync($"/api/v1/sales/orders/{order.GetProperty("document_id").GetString()}");
        Assert.Equal(HttpStatusCode.OK, orderResponse.StatusCode);
    }

    private static async Task<(string Id, string[] Lines)> OpenInspectedAsync(HttpClient client, ReturnsWorld world, Guid warehouse, int daysAgo, int lines, string reason, bool overrideWindow = false)
    {
        var sale = await client.SellAsync(world, daysAgo);
        using var response = await client.PostAsJsonAsync(EngineRmas, new
        {
            customer_id = world.Customer,
            return_channel = "portal",
            source_type = "invoice",
            source_id = sale.Invoice,
            override_window = overrideWindow,
            lines = Enumerable.Range(0, lines).Select(_ => new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = reason }).ToArray(),
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var rma = (await response.ReadJsonAsync()).GetProperty("data").Clone();
        var id = rma.Id();
        var ids = rma.EngineLineIds();
        _ = await client.DoEngineAsync(id, "approve", new { warehouse_id = warehouse, generate_label = false });
        _ = await client.DoEngineAsync(id, "receive-inspect", new { lines = ids.Select(l => new { line_id = l, disposition = "restock_sellable" }).ToArray() });
        return (id, ids);
    }

    private async Task<(ReturnsWorld World, Guid Warehouse)> WorldAsync(string label)
    {
        var world = await factory.SeedReturnsWorldAsync(label);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        return (world, warehouse);
    }
}
