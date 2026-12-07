// <copyright file="ProcurementLandedCostsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementLandedCostTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementLandedCostsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_AllocatesTheCostToTheReceiptLinesAndReturns201()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcCreate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        var receipt = await factory.AddReceiptAsync(world.Tenant, order, 10m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(LandedCostsRoot, CostBody([receipt.Receipt]));
        var json = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = json.GetProperty("data");
        Assert.EndsWith("/" + data.Id(), response.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal(("draft", "100.00", "EUR", "freight", "quantity", "Sea freight"), (data.GetProperty("status").GetString(), data.GetProperty("amount").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("cost_type").GetString(), data.GetProperty("allocation_method").GetString(), data.GetProperty("description").GetString()));
        Assert.False(string.IsNullOrEmpty(data.GetProperty("landed_cost_number").GetString()));
        var allocation = Assert.Single(data.GetProperty("allocations").EnumerateArray());
        Assert.Equal((receipt.Receipt.ToString(), receipt.Line.ToString(), "10.0000", "100.00"), (allocation.GetProperty("purchase_receipt_id").GetString(), allocation.GetProperty("purchase_receipt_line_id").GetString(), allocation.GetProperty("basis_value").GetString(), allocation.GetProperty("allocated_amount").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("posted_at").ValueKind);
    }

    [Fact]
    public async Task Create_ByValueSplitsOnTheCostOfTheReceivedGoods()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcValue");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var first = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent), 10m, unitCost: 1m);
        var second = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent), 10m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(LandedCostsRoot, CostBody([first.Receipt, second.Receipt], "value"), HttpStatusCode.Created);

        var shares = data.GetProperty("allocations").EnumerateArray().ToDictionary(a => a.GetProperty("purchase_receipt_line_id").GetString()!, a => a.GetProperty("allocated_amount").GetString());
        Assert.Equal("9.09", shares[first.Line.ToString()]);
        Assert.Equal("90.91", shares[second.Line.ToString()]);
    }

    [Fact]
    public async Task Create_WithoutAnAllocationBasisIsRejectedWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcNoBasis");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(LandedCostsRoot, CostBody([receipt.Receipt], "weight"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["allocation_method"], await response.ErrorKeysAsync());
        Assert.Equal(0, await factory.LandedCostCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Create_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcBody");
        var foreignSupplier = await factory.AddSupplierAsync(world.Foreign, "FOR-1");
        var foreignOrder = await factory.AddProcurementOrderAsync(world.Foreign, foreignSupplier, PurchaseOrderStatus.Sent);
        var foreignReceipt = await factory.AddReceiptAsync(world.Foreign, foreignOrder);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(LandedCostsRoot, new { });
        using var array = await http.PostAsJsonAsync(LandedCostsRoot, new[] { 1 });
        using var malformed = await http.PostRawBodyAsync(LandedCostsRoot, "{ not json");
        using var enums = await http.PostAsJsonAsync(LandedCostsRoot, new { cost_type = "tax", allocation_method = "magic", amount = 1m, cost_date = ProcurementAgreementsTestSupport.DateText(0), purchase_receipt_ids = new[] { foreignReceipt.Receipt } });
        using var amounts = await http.PostAsJsonAsync(LandedCostsRoot, new { cost_type = "freight", allocation_method = "value", amount = 1.005m, currency = "EU", description = new string('d', 256), cost_date = ProcurementAgreementsTestSupport.DateText(0), purchase_receipt_ids = Array.Empty<Guid>() });
        using var typed = await http.PostAsJsonAsync(LandedCostsRoot, new { cost_type = "freight", allocation_method = "value", amount = "abc", cost_date = "01/02/2026", passive_invoice_id = "x", supplier_id = "y", purchase_receipt_ids = "z" });
        using var foreign = await http.PostAsJsonAsync(LandedCostsRoot, new { cost_type = "freight", allocation_method = "value", amount = 5m, cost_date = ProcurementAgreementsTestSupport.DateText(0), passive_invoice_id = Guid.NewGuid(), supplier_id = foreignSupplier, purchase_receipt_ids = new object[] { foreignReceipt.Receipt, "nope" } });
        using var zero = await http.PostAsJsonAsync(LandedCostsRoot, new { cost_type = "freight", allocation_method = "value", amount = 0m, cost_date = ProcurementAgreementsTestSupport.DateText(0), purchase_receipt_ids = new[] { foreignReceipt.Receipt } });

        Assert.All(new[] { empty, array, malformed, enums, amounts, typed, foreign, zero }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["allocation_method", "amount", "cost_date", "cost_type", "purchase_receipt_ids"], await empty.ErrorKeysAsync());
        Assert.Equal(["allocation_method", "amount", "cost_date", "cost_type", "purchase_receipt_ids"], await array.ErrorKeysAsync());
        Assert.Equal(["allocation_method", "cost_type", "purchase_receipt_ids.0"], await enums.ErrorKeysAsync());
        Assert.Equal(["amount", "currency", "description", "purchase_receipt_ids"], await amounts.ErrorKeysAsync());
        Assert.Equal(["amount", "cost_date", "passive_invoice_id", "purchase_receipt_ids", "supplier_id"], await typed.ErrorKeysAsync());
        Assert.Equal(["passive_invoice_id", "purchase_receipt_ids.0", "purchase_receipt_ids.1", "supplier_id"], await foreign.ErrorKeysAsync());
        Assert.Equal(["amount", "purchase_receipt_ids.0"], await zero.ErrorKeysAsync());
        Assert.Equal(0, await factory.LandedCostCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "lc-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(LandedCostsRoot, CostBody([receipt.Receipt]), key);
        using var replay = await http.PostIdempotentAsync(LandedCostsRoot, CostBody([receipt.Receipt]), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, await factory.LandedCostCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Show_ReturnsTheLandedCostWithItsAllocations()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcShow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        var cost = await factory.AddLandedCostAsync(world.Tenant, receipt);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{LandedCostsRoot}/{cost}");

        Assert.Equal((cost.ToString(), "draft"), (data.Id(), data.GetProperty("status").GetString()));
        _ = Assert.Single(data.GetProperty("allocations").EnumerateArray());
    }

    [Fact]
    public async Task Show_OfAnUnknownLandedCostIsRejectedWith404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("Lc404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{LandedCostsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_FiltersByStatusSortsPagesAndListsColumnValues()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcList");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        _ = await factory.AddLandedCostAsync(world.Tenant, receipt, amount: 10m);
        _ = await factory.AddLandedCostAsync(world.Tenant, receipt, LandedCostStatuses.Posted, 20m);
        _ = await factory.AddLandedCostAsync(world.Tenant, receipt, LandedCostStatuses.Cancelled, 30m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(LandedCostsRoot);
        var posted = await http.ReadDataAsync($"{LandedCostsRoot}?status=posted");
        var sorted = await http.ReadDataAsync($"{LandedCostsRoot}?sort_by=amount&sort_dir=desc");
        var paged = await http.ReadDataAsync($"{LandedCostsRoot}?per_page=2&page=2");
        var values = await http.ReadDataAsync($"{LandedCostsRoot}?grid_values=status");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal("20.00", Assert.Single(posted.EnumerateArray()).GetProperty("amount").GetString());
        Assert.All(all.EnumerateArray(), row => Assert.False(row.TryGetProperty("allocations", out _)));
        Assert.Equal("30.00", sorted[0].GetProperty("amount").GetString());
        Assert.Equal(1, paged.GetArrayLength());
        Assert.Equal(["cancelled", "draft", "posted"], values.EnumerateArray().Select(v => v.GetProperty("value").GetString()!).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Post_AddsTheSharesToTheReceiptAndItsLine()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcPost");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        var cost = await factory.AddLandedCostAsync(world.Tenant, receipt);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{LandedCostsRoot}/{cost}/post", new { }, HttpStatusCode.OK);

        Assert.Equal("posted", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("posted_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("journal_entry_id").ValueKind);
        _ = Assert.Single(data.GetProperty("allocations").EnumerateArray());
        Assert.Equal((100m, 100m), await factory.ReceiptLandedCostAsync(receipt.Receipt, receipt.Line));
        Assert.Equal("posted", (await factory.LandedCostStateAsync(cost)).Status);
    }

    [Theory]
    [InlineData(LandedCostStatuses.Posted)]
    [InlineData(LandedCostStatuses.Cancelled)]
    public async Task Post_OfALandedCostThatIsNotADraftIsRejectedWith422(string status)
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcPostBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        var cost = await factory.AddLandedCostAsync(world.Tenant, receipt, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{LandedCostsRoot}/{cost}/post", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["status"], await response.ErrorKeysAsync());
        Assert.Equal((0m, 0m), await factory.ReceiptLandedCostAsync(receipt.Receipt, receipt.Line));
    }

    [Fact]
    public async Task Post_OfAnUnknownLandedCostIsRejectedWith404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcPost404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{LandedCostsRoot}/{Guid.NewGuid()}/post", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcPostIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        var cost = await factory.AddLandedCostAsync(world.Tenant, receipt);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "lc-post-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync($"{LandedCostsRoot}/{cost}/post", new { }, key);
        using var replay = await http.PostIdempotentAsync($"{LandedCostsRoot}/{cost}/post", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal((100m, 100m), await factory.ReceiptLandedCostAsync(receipt.Receipt, receipt.Line));
    }

    [Fact]
    public async Task Cancel_CancelsADraftWithoutAllocationsInTheAnswer()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcCancel");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        var cost = await factory.AddLandedCostAsync(world.Tenant, receipt);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{LandedCostsRoot}/{cost}/cancel", new { }, HttpStatusCode.OK);

        Assert.Equal("cancelled", data.GetProperty("status").GetString());
        Assert.False(data.TryGetProperty("allocations", out _));
        Assert.Equal("cancelled", (await factory.LandedCostStateAsync(cost)).Status);
    }

    [Theory]
    [InlineData(LandedCostStatuses.Posted)]
    [InlineData(LandedCostStatuses.Cancelled)]
    public async Task Cancel_OfALandedCostThatIsNotADraftIsRejectedWith422(string status)
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcCancelBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var receipt = await factory.AddReceiptAsync(world.Tenant, await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent));
        var cost = await factory.AddLandedCostAsync(world.Tenant, receipt, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{LandedCostsRoot}/{cost}/cancel", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["status"], await response.ErrorKeysAsync());
        Assert.Equal(status, (await factory.LandedCostStateAsync(cost)).Status);
    }

    [Fact]
    public async Task Cancel_OfAnUnknownLandedCostIsRejectedWith404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("LcCancel404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{LandedCostsRoot}/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
