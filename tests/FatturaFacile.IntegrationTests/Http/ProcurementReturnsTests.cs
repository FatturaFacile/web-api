// <copyright file="ProcurementReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementReceiptsReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Index_ListsTheLatestReturnDateFirstWithTheirLines()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtIndex");
        var order = await SeedOrderAsync(world.Tenant);
        var older = await factory.AddReturnAsync(world.Tenant, order, credit: true, daysAgo: 4);
        var newer = await factory.AddReturnAsync(world.Tenant, order, credit: false, daysAgo: 1);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync(ReturnsRoot);

        Assert.Equal([newer.ToString(), older.ToString()], data.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(("replacement_requested", 20m, "Damaged"), (data[0].GetProperty("status").GetString(), data[0].GetProperty("total_amount").GetDecimal(), data[0].GetProperty("reason").GetString()));
        var line = Assert.Single(data[0].GetProperty("lines").EnumerateArray());
        Assert.Equal(("2.0000", "10.0000", "20.00", "Cracked"), (line.GetProperty("quantity_returned").GetString(), line.GetProperty("unit_price").GetString(), line.GetProperty("line_total").GetString(), line.GetProperty("reason").GetString()));
    }

    [Fact]
    public async Task Index_SupportsTheGridProtocol()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtGrid");
        var order = await SeedOrderAsync(world.Tenant);
        _ = await factory.AddReturnAsync(world.Tenant, order, credit: true, daysAgo: 3);
        _ = await factory.AddReturnAsync(world.Tenant, order, credit: true, daysAgo: 2);
        _ = await factory.AddReturnAsync(world.Tenant, order, credit: false, daysAgo: 1);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var filtered = await http.ReadDataAsync($"{ReturnsRoot}?filter[status][]=credit_requested");
        var paged = await http.ReadDataAsync($"{ReturnsRoot}?per_page=2&page=2");
        var sorted = await http.ReadDataAsync($"{ReturnsRoot}?sort_by=return_date&sort_dir=asc");
        var values = await http.ReadDataAsync($"{ReturnsRoot}?grid_values=status");

        Assert.Equal(2, filtered.GetArrayLength());
        Assert.Equal(1, paged.GetArrayLength());
        Assert.Equal("credit_requested", sorted[0].GetProperty("status").GetString());
        Assert.Equal(["credit_requested", "replacement_requested"], values.EnumerateArray().Select(v => v.GetProperty("value").GetString()!).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Show_ReturnsTheReturnWithItsLines()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtShow");
        var order = await SeedOrderAsync(world.Tenant);
        var purchaseReturn = await factory.AddReturnAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{ReturnsRoot}/{purchaseReturn}");

        Assert.Equal((purchaseReturn.ToString(), order.ToString(), "credit_requested"), (data.Id(), data.GetProperty("purchase_order_id").GetString(), data.GetProperty("status").GetString()));
        Assert.StartsWith("RTV-", data.GetProperty("return_number").GetString(), StringComparison.Ordinal);
        _ = Assert.Single(data.GetProperty("lines").EnumerateArray());
    }

    [Fact]
    public async Task Show_OfAnUnknownReturnIsRejectedWith404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtShow404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{ReturnsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreditNote_LinksTheCreditNoteDocumentOfTheSupplier()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtCredit");
        var order = await SeedOrderAsync(world.Tenant);
        var purchaseReturn = await factory.AddReturnAsync(world.Tenant, order);
        var document = await factory.AddPassiveInvoiceAsync(world.Tenant, await factory.OrderSupplierAsync(order), new PassiveInvoiceSeed { Number = "CN-77", DocumentType = "TD04", Net = 20m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{ReturnsRoot}/{purchaseReturn}/credit-note", new { passive_invoice_id = document.Id }, HttpStatusCode.OK);

        Assert.Equal("credited", data.GetProperty("status").GetString());
        _ = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal(("credited", document.Id, "CN-77"), await factory.ReturnStateAsync(purchaseReturn));
    }

    [Fact]
    public async Task CreditNote_AReferenceAloneIsEnoughAndWinsOverTheDocumentNumber()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtRef");
        var order = await SeedOrderAsync(world.Tenant);
        var first = await factory.AddReturnAsync(world.Tenant, order);
        var second = await factory.AddReturnAsync(world.Tenant, order);
        var document = await factory.AddPassiveInvoiceAsync(world.Tenant, await factory.OrderSupplierAsync(order), new PassiveInvoiceSeed { Number = "CN-88", DocumentType = "TD04" });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await http.PostForDataAsync($"{ReturnsRoot}/{first}/credit-note", new { credit_note_reference = " REF-1 " }, HttpStatusCode.OK);
        _ = await http.PostForDataAsync($"{ReturnsRoot}/{second}/credit-note", new { passive_invoice_id = document.Id, credit_note_reference = "MY-REF" }, HttpStatusCode.OK);

        Assert.Equal(("credited", null, "REF-1"), await factory.ReturnStateAsync(first));
        Assert.Equal(("credited", document.Id, "MY-REF"), await factory.ReturnStateAsync(second));
    }

    [Fact]
    public async Task CreditNote_WithoutADocumentOrAReferenceIsRejectedWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtNeither");
        var order = await SeedOrderAsync(world.Tenant);
        var purchaseReturn = await factory.AddReturnAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{ReturnsRoot}/{purchaseReturn}/credit-note";

        using var empty = await http.PostAsJsonAsync(path, new { });
        using var noBody = await http.PostNoBodyAsync(path);
        using var blank = await http.PostAsJsonAsync(path, new { credit_note_reference = "  ", passive_invoice_id = (Guid?)null });

        Assert.All(new[] { empty, noBody, blank }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["passive_invoice_id"], await empty.ErrorKeysAsync());
        Assert.Equal(["passive_invoice_id"], await noBody.ErrorKeysAsync());
        Assert.Equal(["passive_invoice_id"], await blank.ErrorKeysAsync());
        Assert.Equal("credit_requested", (await factory.ReturnStateAsync(purchaseReturn)).Status);
    }

    [Fact]
    public async Task CreditNote_OfAReturnThatDoesNotWaitForCreditIsRejectedWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtState");
        var order = await SeedOrderAsync(world.Tenant);
        var replacement = await factory.AddReturnAsync(world.Tenant, order, credit: false);
        var credited = await factory.AddReturnAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostForDataAsync($"{ReturnsRoot}/{credited}/credit-note", new { credit_note_reference = "CN-1" }, HttpStatusCode.OK);

        using var onReplacement = await http.PostAsJsonAsync($"{ReturnsRoot}/{replacement}/credit-note", new { credit_note_reference = "CN-2" });
        using var twice = await http.PostAsJsonAsync($"{ReturnsRoot}/{credited}/credit-note", new { credit_note_reference = "CN-3" });

        Assert.All(new[] { onReplacement, twice }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["status"], await onReplacement.ErrorKeysAsync());
        Assert.Equal(["status"], await twice.ErrorKeysAsync());
        Assert.Equal("CN-1", (await factory.ReturnStateAsync(credited)).Reference);
    }

    [Fact]
    public async Task CreditNote_RejectsADocumentThatIsNotACreditNoteOfTheSupplierOfTheReturn()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtDoc");
        var order = await SeedOrderAsync(world.Tenant);
        var purchaseReturn = await factory.AddReturnAsync(world.Tenant, order);
        var supplier = await factory.OrderSupplierAsync(order);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "INV-1", DocumentType = "TD01" });
        var otherSupplier = await factory.AddSupplierAsync(world.Tenant, "OTH-" + Guid.NewGuid().ToString("N")[..4]);
        var foreignNote = await factory.AddPassiveInvoiceAsync(world.Tenant, otherSupplier, new PassiveInvoiceSeed { Number = "CN-9", DocumentType = "TD04" });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{ReturnsRoot}/{purchaseReturn}/credit-note";

        using var notCredit = await http.PostAsJsonAsync(path, new { passive_invoice_id = invoice.Id });
        using var wrongSupplier = await http.PostAsJsonAsync(path, new { passive_invoice_id = foreignNote.Id });

        Assert.All(new[] { notCredit, wrongSupplier }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["passive_invoice_id"], await notCredit.ErrorKeysAsync());
        Assert.Equal(["passive_invoice_id"], await wrongSupplier.ErrorKeysAsync());
        Assert.Equal("credit_requested", (await factory.ReturnStateAsync(purchaseReturn)).Status);
    }

    [Fact]
    public async Task CreditNote_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtBody");
        var order = await SeedOrderAsync(world.Tenant);
        var purchaseReturn = await factory.AddReturnAsync(world.Tenant, order);
        var foreignSupplier = await factory.AddSupplierAsync(world.Foreign, "FOR-1");
        var foreignOrder = await factory.AddProcurementOrderAsync(world.Foreign, foreignSupplier, PurchaseOrderStatus.Sent);
        var foreignNote = await factory.AddPassiveInvoiceAsync(world.Foreign, await factory.OrderSupplierAsync(foreignOrder), new PassiveInvoiceSeed { Number = "CN-F", DocumentType = "TD04" });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{ReturnsRoot}/{purchaseReturn}/credit-note";

        using var types = await http.PostAsJsonAsync(path, new { passive_invoice_id = "x", credit_note_reference = 5 });
        using var unknown = await http.PostAsJsonAsync(path, new { passive_invoice_id = Guid.NewGuid() });
        using var foreign = await http.PostAsJsonAsync(path, new { passive_invoice_id = foreignNote.Id });
        using var longReference = await http.PostAsJsonAsync(path, new { credit_note_reference = new string('r', 101) });
        using var malformed = await http.PostRawBodyAsync(path, "{ not json");

        Assert.All(new[] { types, unknown, foreign, longReference }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["credit_note_reference", "passive_invoice_id"], await types.ErrorKeysAsync());
        Assert.Equal(["passive_invoice_id"], await unknown.ErrorKeysAsync());
        Assert.Equal(["passive_invoice_id"], await foreign.ErrorKeysAsync());
        Assert.Equal(["credit_note_reference"], await longReference.ErrorKeysAsync());
        Assert.False(malformed.IsSuccessStatusCode);
        Assert.Equal("credit_requested", (await factory.ReturnStateAsync(purchaseReturn)).Status);
    }

    [Fact]
    public async Task CreditNote_OfAnUnknownReturnIsRejectedWith404()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtCredit404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{ReturnsRoot}/{Guid.NewGuid()}/credit-note", new { credit_note_reference = "CN-1" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreditNote_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("RtIdem");
        var order = await SeedOrderAsync(world.Tenant);
        var purchaseReturn = await factory.AddReturnAsync(world.Tenant, order);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "rt-" + Guid.NewGuid().ToString("N");
        var path = $"{ReturnsRoot}/{purchaseReturn}/credit-note";

        using var first = await http.PostIdempotentAsync(path, new { credit_note_reference = "CN-1" }, key);
        using var replay = await http.PostIdempotentAsync(path, new { credit_note_reference = "CN-1" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(("credited", null, "CN-1"), await factory.ReturnStateAsync(purchaseReturn));
    }

    private async Task<Guid> SeedOrderAsync(Guid tenant)
    {
        var supplier = await factory.AddSupplierAsync(tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        return await factory.AddProcurementOrderAsync(tenant, supplier, PurchaseOrderStatus.Sent);
    }
}
