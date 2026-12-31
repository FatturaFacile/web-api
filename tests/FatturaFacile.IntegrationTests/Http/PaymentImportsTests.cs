// <copyright file="PaymentImportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PaymentImportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PaymentImportsTestSupport.Root;

    [Fact]
    public async Task Import_BooksTheCreditThatNamesAnInvoice_AndIgnoresDebits()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsMatch");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var number = invoice.GetProperty("invoice_number").GetString();

        var import = await client.ImportAsync(CamtEntry.Credit(122m, "Payment " + number), CamtEntry.Debit(10m, "Bank charges"));
        var line = Assert.Single(import.GetProperty("lines").EnumerateArray());
        var paid = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal((1, 1, 0), (import.GetProperty("total_entries").GetInt32(), import.GetProperty("matched_entries").GetInt32(), import.GetProperty("duplicate_entries").GetInt32()));
        Assert.Equal("statement.xml", import.GetProperty("file_name").GetString());
        Assert.Equal(("matched", invoice.Id(), 122m), (line.GetProperty("status").GetString(), line.GetProperty("invoice_id").GetString(), line.GetProperty("amount").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, line.GetProperty("payment_id").ValueKind);
        Assert.Equal("paid", paid.GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task Import_OfTheSameStatementTwice_CountsTheDuplicates()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsDuplicate");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var xml = PaymentImportsTestSupport.BuildCamt(CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()));

        using var first = await client.UploadImportAsync(xml);
        using var second = await client.UploadImportAsync(xml);
        var again = (await second.ReadJsonAsync()).GetProperty("data");
        var paid = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal((1, 0), (again.GetProperty("duplicate_entries").GetInt32(), again.GetProperty("matched_entries").GetInt32()));
        Assert.Equal("122.00", paid.GetProperty("total_paid").GetString());
    }

    [Fact]
    public async Task Import_OfACreditInAnotherCurrency_StaysUnmatchedWithANote()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsCurrency");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var number = invoice.GetProperty("invoice_number").GetString();

        var import = await client.ImportAsync(CamtEntry.Credit(122m, "Payment " + number, "CHF"));
        var line = Assert.Single(import.GetProperty("lines").EnumerateArray());

        Assert.Equal(0, import.GetProperty("matched_entries").GetInt32());
        Assert.Equal("unmatched", line.GetProperty("status").GetString());
        Assert.Equal("Currency mismatch with invoice " + number + ".", line.GetProperty("note").GetString());
        Assert.Equal(JsonValueKind.Null, line.GetProperty("invoice_id").ValueKind);
    }

    [Fact]
    public async Task ManualMatch_BooksAnUnmatchedLine_OnlyOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsManual");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var import = await client.ImportAsync(CamtEntry.Credit(50m, "Unknown reference"));
        var lineId = import.FirstLineId("unmatched");

        using var match = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{lineId}/match", new { invoice_id = invoice.Id() });
        var matched = (await match.ReadJsonAsync()).GetProperty("data");
        using var again = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{lineId}/match", new { invoice_id = invoice.Id() });
        var partial = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal(HttpStatusCode.OK, match.StatusCode);
        Assert.Equal(("matched", invoice.Id()), (matched.GetProperty("status").GetString(), matched.GetProperty("invoice_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, matched.GetProperty("payment_id").ValueKind);
        Assert.Equal("50.00", partial.GetProperty("total_paid").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("line"));
    }

    [Fact]
    public async Task ManualMatch_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsManualInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var proforma = await client.CreateInvoiceAsync(contact, "proforma");
        var import = await client.ImportAsync(CamtEntry.Credit(500m, "Unknown reference"), CamtEntry.Credit(10m, "Another reference"));
        var big = import.GetProperty("lines").EnumerateArray().Single(l => l.GetProperty("amount").AsDecimal() == 500m).Id();
        var small = import.GetProperty("lines").EnumerateArray().Single(l => l.GetProperty("amount").AsDecimal() == 10m).Id();

        using var missing = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{small}/match", new { });
        using var unknownInvoice = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{small}/match", new { invoice_id = Guid.CreateVersion7() });
        using var exceeds = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{big}/match", new { invoice_id = invoice.Id() });
        using var onProforma = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{small}/match", new { invoice_id = proforma.Id() });
        using var wrongLine = await client.PostAtAsync($"{Root}/{import.Id()}/lines/{Guid.CreateVersion7()}/match", new { invoice_id = invoice.Id() });
        using var wrongImport = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/lines/{small}/match", new { invoice_id = invoice.Id() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("invoice_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownInvoice.StatusCode);
        Assert.True((await unknownInvoice.ReadJsonAsync()).HasError("invoice_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exceeds.StatusCode);
        Assert.True((await exceeds.ReadJsonAsync()).HasError("amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onProforma.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongLine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongImport.StatusCode);
    }

    [Fact]
    public async Task Upload_OfAnInvalidFile_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var valid = PaymentImportsTestSupport.BuildCamt(CamtEntry.Credit(1m, "x"));

        using var notXml = await client.UploadImportAsync("this is not xml");
        using var noEntries = await client.UploadImportAsync("<Document><BkToCstmrStmt/></Document>");
        using var extension = await client.UploadImportAsync(valid, "statement.pdf");
        using var field = await client.UploadImportAsync(valid, field: "statement");
        using var empty = await client.PostAsync(new Uri(Root, UriKind.Relative), new MultipartFormDataContent().Readable());
        using var text = await client.UploadImportAsync(valid, "statement.txt");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notXml.StatusCode);
        Assert.Equal("invalid_camt_file", (await notXml.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noEntries.StatusCode);
        Assert.Equal("invalid_camt_file", (await noEntries.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, extension.StatusCode);
        Assert.True((await extension.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, field.StatusCode);
        Assert.True((await field.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.Created, text.StatusCode);
    }

    [Fact]
    public async Task IndexAndShow_ListTheImportsWithTheirLines()
    {
        var world = await factory.SeedCatalogWorldAsync("ImportsList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.ImportAsync(CamtEntry.Credit(10m, "one"));
        _ = await client.ImportAsync(CamtEntry.Credit(20m, "two"));
        _ = await client.ImportAsync(CamtEntry.Credit(30m, "three"));

        using var all = await client.GetAtAsync(Root);
        using var page = await client.GetAtAsync($"{Root}?per_page=2&page=2");
        using var show = await client.GetAtAsync($"{Root}/{first.Id()}");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        var pageBody = await page.ReadJsonAsync();
        var shown = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(3, (await all.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal((2, 3, 1), (pageBody.GetProperty("meta").GetProperty("current_page").GetInt32(), pageBody.GetProperty("meta").GetProperty("total").GetInt32(), pageBody.GetProperty("data").GetArrayLength()));
        Assert.Equal(first.Id(), shown.Id());
        Assert.Single(shown.GetProperty("lines").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
