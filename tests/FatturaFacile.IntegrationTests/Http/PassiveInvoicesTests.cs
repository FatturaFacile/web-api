// <copyright file="PassiveInvoicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PassiveInvoicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.PassiveInvoicesRoot;

    [Fact]
    public async Task Index_ListsTheReceivedDocumentsWithGridSupport()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveIndex");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "L-1" });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "L-2", DocumentType = "TD04" });

        using var all = await client.GetAtAsync(Root + "?sort_by=invoice_number&sort_dir=desc");
        using var filter = await client.GetAtAsync(Root + "?filter[document_type][]=TD04");
        using var values = await client.GetAtAsync(Root + "?grid_values=document_type");

        Assert.Equal(["L-2", "L-1"], (await all.ReadJsonAsync()).Strings("invoice_number"));
        Assert.Equal(1, (await filter.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("document_type", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task ReceiveXml_RegistersTheDocumentItsSupplierItsLinesAndItsWithholdings()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveReceive");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "FT-100", Withholding = true, Competence = true });

        using var response = await client.UploadFileAsync(Root + "/receive-xml", "file", xml);
        var entry = Assert.Single((await response.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var invoice = entry.GetProperty("invoice");
        var lines = await client.GetDataAsync($"{PurchasesTestSupport.SupplierInvoicesRoot}/{invoice.Id()}/lines");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(entry.GetProperty("duplicate").GetBoolean());
        Assert.Equal("FT-100", invoice.GetProperty("invoice_number").GetString());
        Assert.Equal("TD01", invoice.GetProperty("document_type").GetString());
        Assert.Equal("2026-03-05", invoice.GetProperty("date").GetString());
        Assert.Equal("2026-04-05", invoice.GetProperty("due_date").GetString());
        Assert.Equal(122m, invoice.GetProperty("total_amount").AsDecimal());
        Assert.Equal(100m, invoice.GetProperty("total_net").AsDecimal());
        Assert.Equal(22m, invoice.GetProperty("total_tax").AsDecimal());
        Assert.Equal(20m, invoice.GetProperty("withholding_tax_amount").AsDecimal());
        Assert.NotEqual(JsonValueKind.Null, invoice.GetProperty("gl_journal_entry_id").ValueKind);
        Assert.Equal("Fornitore Srl", invoice.GetProperty("supplier_name").GetString());
        Assert.Equal(JsonValueKind.Array, invoice.GetProperty("withholdings").ValueKind);
        var line = Assert.Single(lines.EnumerateArray());
        Assert.Equal("Consulting", line.GetProperty("description").GetString());
        Assert.Equal("2026-01-01", line.GetProperty("competence_start_date").GetString());
        Assert.Equal("2026-03-31", line.GetProperty("competence_end_date").GetString());
    }

    [Fact]
    public async Task ReceiveXml_ReturnsADuplicateInsteadOfRegisteringTheSameDocumentTwice()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveDuplicate");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "FT-DUP" });

        using var first = await client.UploadFileAsync(Root + "/receive-xml", "file", xml);
        using var second = await client.UploadFileAsync(Root + "/receive-xml", "file", xml, "again.xml");
        using var list = await client.GetAtAsync(Root);
        var firstId = Assert.Single((await first.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("invoice").Id();
        var secondEntry = Assert.Single((await second.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.True(secondEntry.GetProperty("duplicate").GetBoolean());
        Assert.Equal(firstId, secondEntry.GetProperty("invoice").Id());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task ReceiveXml_StoresCreditNotesAndAcceptsSignedFiles_AndTheRecipientMayBeMatchedByFiscalCode()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveCredit");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var credit = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "NC-1", DocumentType = "TD04" });
        var byFiscalCode = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = "11111111111", Number = "FT-FC", RecipientFiscalCode = PurchasesTestSupport.TenantFiscalCode, SupplierName = "Second Supplier", SupplierVat = "22222222222" });

        using var creditResponse = await client.UploadFileAsync(Root + "/receive-xml", "file", credit, "credit.xml.p7m");
        using var fiscalResponse = await client.UploadFileAsync(Root + "/receive-xml", "file", byFiscalCode);
        var creditId = Assert.Single((await creditResponse.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("invoice");
        using var pay = await client.PostAtAsync($"{PurchasesTestSupport.SupplierInvoicesRoot}/{creditId.Id()}/mark-paid");

        Assert.Equal(HttpStatusCode.Created, creditResponse.StatusCode);
        Assert.Equal("TD04", creditId.GetProperty("document_type").GetString());
        Assert.Equal(HttpStatusCode.Created, fiscalResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pay.StatusCode);
    }

    [Fact]
    public async Task ReceiveXml_ReusesAnExistingSupplierByVatNumber()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveSupplier");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "S-1" });
        var second = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "S-2" });

        using var one = await client.UploadFileAsync(Root + "/receive-xml", "file", first);
        using var two = await client.UploadFileAsync(Root + "/receive-xml", "file", second);
        var oneSupplier = Assert.Single((await one.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("invoice").GetProperty("supplier_id").GetString();
        var twoSupplier = Assert.Single((await two.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("invoice").GetProperty("supplier_id").GetString();

        Assert.Equal(oneSupplier, twoSupplier);
    }

    [Fact]
    public async Task ReceiveXml_RefusesAFileAddressedToAnotherCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveMismatch");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = "99999999999", Number = "FT-MIS" });

        using var response = await client.UploadFileAsync(Root + "/receive-xml", "file", xml);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("file"));
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Theory]
    [InlineData("<FatturaElettronica")]
    [InlineData("<Other/>")]
    [InlineData("<FatturaElettronica><FatturaElettronicaBody/></FatturaElettronica>")]
    [InlineData("<FatturaElettronica><FatturaElettronicaHeader><CedentePrestatore><DatiAnagrafici/></CedentePrestatore></FatturaElettronicaHeader></FatturaElettronica>")]
    [InlineData("<FatturaElettronica><FatturaElettronicaHeader><CedentePrestatore><DatiAnagrafici><IdFiscaleIVA><IdPaese>ITALY</IdPaese></IdFiscaleIVA></DatiAnagrafici></CedentePrestatore></FatturaElettronicaHeader><FatturaElettronicaBody/></FatturaElettronica>")]
    [InlineData("<FatturaElettronica><FatturaElettronicaHeader><CedentePrestatore><DatiAnagrafici/></CedentePrestatore></FatturaElettronicaHeader><FatturaElettronicaBody/></FatturaElettronica>")]
    public async Task ReceiveXml_RefusesFilesThatAreNotFatturaPa(string content)
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveInvalidXml");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.UploadFileAsync(Root + "/receive-xml", "file", content);
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("invalid_fatturapa", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReceiveXml_RefusesADoctypeDeclaration()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveDoctype");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.UploadFileAsync(Root + "/receive-xml", "file", "<!DOCTYPE x [<!ENTITY e \"v\">]><FatturaElettronica/>");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("invalid_fatturapa", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReceiveXml_ValidatesTheUploadedFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveUpload");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "FT-UP" });

        using var noFile = await client.PostAsync(new Uri(Root + "/receive-xml", UriKind.Relative), new MultipartFormDataContent().Readable());
        using var wrongType = await client.UploadFileAsync(Root + "/receive-xml", "file", xml, "invoice.pdf");
        using var wrongField = await client.UploadFileAsync(Root + "/receive-xml", "attachment", xml);
        using var longName = await client.UploadFileAsync(Root + "/receive-xml", "file", xml, new string('n', 300) + ".xml");
        using var tooBig = await client.UploadFileAsync(Root + "/receive-xml", "file", new string('a', (10 * 1024 * 1024) + 10));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.True((await noFile.ReadJsonAsync()).HasError("file"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("file"));
        Assert.True((await wrongField.ReadJsonAsync()).HasError("file"));
        Assert.True((await longName.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooBig.StatusCode);
        Assert.True((await tooBig.ReadJsonAsync()).HasError("file"));
    }

    [Fact]
    public async Task ImportSdi_RegistersTheDocumentAndMarksTheEndpointDeprecated()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveSdi");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "SDI-1" });

        using var first = await client.UploadFileAsync(Root + "/import-sdi", "xml_file", xml);
        using var second = await client.UploadFileAsync(Root + "/import-sdi", "xml_file", xml);
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var replay = (await second.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(first.Headers.GetValues("X-Deprecated")));
        Assert.Contains("/api/v1/purchases/passive-invoices/receive-xml", Assert.Single(first.Headers.GetValues("Link")), StringComparison.Ordinal);
        Assert.Contains("successor-version", Assert.Single(first.Headers.GetValues("Link")), StringComparison.Ordinal);
        Assert.Equal("SDI-1", data.GetProperty("invoice_number").GetString());
        Assert.Equal("Fornitore Srl", data.GetProperty("supplier").GetString());
        Assert.False(data.GetProperty("duplicate").GetBoolean());
        Assert.Equal(1, data.GetProperty("documents").GetInt32());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.True(replay.GetProperty("duplicate").GetBoolean());
        Assert.Equal(data.Id(), replay.Id());
    }

    [Fact]
    public async Task ImportSdi_ValidatesTheUploadedFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("PassiveSdiInvalid");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "SDI-2" });

        using var noFile = await client.PostAsync(new Uri(Root + "/import-sdi", UriKind.Relative), new MultipartFormDataContent().Readable());
        using var signed = await client.UploadFileAsync(Root + "/import-sdi", "xml_file", xml, "invoice.xml.p7m");
        using var wrongField = await client.UploadFileAsync(Root + "/import-sdi", "file", xml);
        using var broken = await client.UploadFileAsync(Root + "/import-sdi", "xml_file", "<broken");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.True((await noFile.ReadJsonAsync()).HasError("xml_file"));
        Assert.True((await signed.ReadJsonAsync()).HasError("xml_file"));
        Assert.True((await wrongField.ReadJsonAsync()).HasError("xml_file"));
        Assert.Equal("invalid_fatturapa", (await broken.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
