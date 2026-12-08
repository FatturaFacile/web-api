// <copyright file="SwissFiscalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissFiscalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/swiss-fiscal";

    private static readonly object Creditor = new { name = "Muster AG", street = "Bahnhofstrasse", building_number = "1", postal_code = "8000", town = "Zürich", country = "CH" };

    [Fact]
    public async Task VatRates_AreListedForReaders_AndHiddenFromTheOthers()
    {
        var world = await factory.SeedSdiWorldAsync("SwissRates");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var rates = await reader.GetAtAsync(Root + "/vat-rates");
        using var forbidden = await denied.PostAsJsonAsync(Root + "/camt054", new { xml = "<Document/>" });
        using var readOnly = await reader.PostAsJsonAsync(Root + "/camt054", new { xml = "<Document/>" });
        using var unauthenticated = await anonymous.GetAtAsync(Root + "/vat-rates");

        Assert.Equal(HttpStatusCode.OK, rates.StatusCode);
        Assert.Equal(4, (await rates.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task QrBill_ReturnsThePdfOrTheData()
    {
        var world = await factory.SeedSdiWorldAsync("SwissQrBill");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bill = new { iban = "CH93 0076 2011 6238 5295 7", currency = "CHF", amount = 1949.75, reference_type = "NON", creditor = Creditor };

        using var pdf = await client.PostAsJsonAsync(Root + "/qr-bills", bill);
        using var json = await client.PostAsJsonAsync(Root + "/qr-bills", new { bill.iban, bill.currency, amount = "10.5", bill.reference_type, creditor = Creditor, format = "json" });

        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType!.MediaType);
        Assert.Contains("qr-bill-open.pdf", pdf.Content.Headers.ContentDisposition!.ToString(), StringComparison.Ordinal);
        Assert.Equal("%PDF"u8.ToArray(), (await pdf.Content.ReadAsByteArrayAsync())[..4]);
        var data = (await json.ReadJsonAsync()).GetProperty("data");
        Assert.Contains("\n10.50\nCHF\n", data.GetProperty("payload").GetString(), StringComparison.Ordinal);
        Assert.Equal("NON", data.GetProperty("reference_type").GetString());
        Assert.StartsWith("<svg", data.GetProperty("qr_svg").GetString(), StringComparison.Ordinal);
        Assert.False(data.TryGetProperty("pdf", out _));
    }

    [Fact]
    public async Task QrBill_ReportsFieldAndRuleErrors()
    {
        var world = await factory.SeedSdiWorldAsync("SwissQrBillInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var fields = await client.PostAsJsonAsync(Root + "/qr-bills", new { currency = "USD", creditor = "x", debtor = new { street = 5 } });
        using var rule = await client.PostAsJsonAsync(Root + "/qr-bills", new { iban = "CH9300762011623852957", currency = "CHF", reference_type = "QRR", creditor = Creditor });

        var errors = await fields.ReadJsonAsync();
        foreach (var field in new[] { "iban", "currency", "reference_type", "creditor", "debtor.street", "debtor.name" })
        {
            Assert.True(errors.HasError(field), field);
        }

        var problem = await rule.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rule.StatusCode);
        Assert.Equal("swiss_fiscal_rule_violation", problem.GetProperty("code").GetString());
        Assert.Contains("requires a QR-IBAN", problem.GetProperty("detail").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task FiscalDocument_IsTheFatturaPaOfAnOwnInvoice()
    {
        var world = await factory.SeedSdiWorldAsync("SwissFiscalDocument");
        var other = await factory.SeedSdiWorldAsync("SwissFiscalOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer));
        var id = invoice.GetProperty("id").GetString();

        using var document = await client.PostAsJsonAsync(Root + "/fiscal-documents", new { country = "IT", invoice_id = id });
        using var foreign = await stranger.PostAsJsonAsync(Root + "/fiscal-documents", new { country = "IT", invoice_id = id });
        using var invalid = await client.PostAsJsonAsync(Root + "/fiscal-documents", new { country = "CH", invoice_id = "x" });

        Assert.Equal(HttpStatusCode.OK, document.StatusCode);
        Assert.Equal("application/xml", document.Content.Headers.ContentType!.MediaType);
        Assert.Contains($"fattura-{id}.xml", document.Content.Headers.ContentDisposition!.ToString(), StringComparison.Ordinal);
        Assert.Contains("FatturaElettronica", await document.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Contains("Unknown invoice.", (await foreign.ReadJsonAsync()).GetProperty("detail").GetString(), StringComparison.Ordinal);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("country"));
        Assert.True(errors.HasError("invoice_id"));
    }

    [Fact]
    public async Task Camt054_ReadsTheNotification()
    {
        var world = await factory.SeedSdiWorldAsync("SwissCamt");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string xml = "<Document><Ntry><Amt Ccy=\"CHF\">10.00</Amt><CdtDbtInd>CRDT</CdtDbtInd></Ntry></Document>";

        using var parsed = await client.PostAsJsonAsync(Root + "/camt054", new { xml });
        using var wrong = await client.PostAsJsonAsync(Root + "/camt054", new { xml = "<a/>" });
        using var missing = await client.PostAsJsonAsync(Root + "/camt054", new { });

        var entry = Assert.Single((await parsed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("10.00", entry.GetProperty("amount").GetString());
        Assert.True(entry.GetProperty("credit").GetBoolean());
        Assert.Equal("swiss_fiscal_rule_violation", (await wrong.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await missing.ReadJsonAsync()).HasError("xml"));
    }
}
