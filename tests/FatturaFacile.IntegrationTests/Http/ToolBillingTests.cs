// <copyright file="ToolBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The invoice, quote and letter tools over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ToolBillingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Tools = "/api/v1/tools";

    private static readonly object Party = new { name = "Test SA", street = "Via Nassa", postal_code = "6900", town = "Lugano" };

    /// <summary>Invoices, quotes and letters are calculated and printed in the document language.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_AreCalculatedAndPrinted()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsBilling");
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient();
        var invoice = new
        {
            sender = Party,
            customer = Party,
            iban = "CH4431999123000889012",
            number = "2026-001",
            date = "2026-03-02",
            term_days = 30,
            currency = "CHF",
            language = "de",
            lines = new[] { new { description = "Consulting", quantity = 1m, unit_price = 1234.5m } },
        };
        var letter = new { sender = Party, recipient = Party, date = "2026-03-02", subject = "Offer", body = "Hello.", language = "fr" };

        using var calculated = await member.PostJsonAsync($"{Tools}/qr-invoice/calculate", invoice);
        using var pdf = await member.PostJsonAsync($"{Tools}/qr-invoice/pdf", invoice);
        using var quote = await member.PostJsonAsync($"{Tools}/quote/pdf", invoice);
        using var checkedLetter = await member.PostJsonAsync($"{Tools}/commercial-letter/calculate", letter);
        using var letterPdf = await member.PostJsonAsync($"{Tools}/commercial-letter/pdf", letter);
        using var catalog = await member.GetAtAsync($"{Tools}/commercial-letter/templates?language=de");
        using var sender = await member.GetAtAsync($"{Tools}/sender");
        using var incomplete = await member.PostJsonAsync($"{Tools}/quote/pdf", new { currency = "CHF" });
        using var badLanguage = await member.GetAtAsync($"{Tools}/commercial-letter/templates?language=es");
        using var unsigned = await anonymous.PostJsonAsync($"{Tools}/qr-invoice/calculate", invoice);

        var result = await calculated.DataAsync();
        Assert.Equal(1234.5m, result.GetProperty("total").GetDecimal());
        Assert.Equal("Rechnung-2026-001.pdf", result.GetProperty("file_name").GetString());
        Assert.Equal("Lettre-Test-SA-2026-03-02.pdf", (await checkedLetter.DataAsync()).GetProperty("file_name").GetString());
        foreach (var response in new[] { pdf, quote, letterPdf })
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        }

        var templates = await catalog.DataAsync();
        Assert.Equal(12, templates.GetProperty("templates").GetArrayLength());
        Assert.Equal("Freundliche Grüsse", templates.GetProperty("closing").GetString());
        Assert.Equal(HttpStatusCode.OK, sender.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLanguage.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
    }

    /// <summary>A saved quote makes one invoice with the next number, and both show in the lists.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Quote_MakesOneInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("ToolsQuoteInvoice");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var payload = new { number = "2026-007", date = "2026-03-02", currency = "CHF", total = 50, status = "issued", customer = Party, sender = Party };
        var empty = await owner.CreateAsync($"{Tools}/quote/documents", new { title = "Empty", schema_version = 1, payload = new { number = "2026-008" } });
        // The newest quote is the one whose sender the next document starts from
        var quote = await owner.CreateAsync($"{Tools}/quote/documents", new { title = "Offer", schema_version = 1, payload });

        using var first = await owner.PostJsonAsync($"{Tools}/quote/documents/{quote.Id()}/invoice", new { date = "2026-04-01" });
        using var again = await owner.PostJsonAsync($"{Tools}/quote/documents/{quote.Id()}/invoice", new { });
        using var refused = await owner.PostJsonAsync($"{Tools}/quote/documents/{empty.Id()}/invoice", new { });
        using var missing = await owner.PostJsonAsync($"{Tools}/quote/documents/{Guid.NewGuid()}/invoice", new { });
        using var invoices = await owner.GetAtAsync($"{Tools}/qr-invoice/overview");
        using var quotes = await owner.GetAtAsync($"{Tools}/quote/overview");

        var invoice = await first.DataAsync();
        Assert.Equal(invoice.Id(), (await again.DataAsync()).Id());
        var content = invoice.GetProperty("payload");
        Assert.Equal("2026-04-01", content.GetProperty("date").GetString());
        Assert.Equal("draft", content.GetProperty("status").GetString());
        Assert.Equal(quote.Id(), content.GetProperty("sourceQuoteId").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, (await invoices.DataAsync()).GetProperty("documents").GetArrayLength());
        var list = await quotes.DataAsync();
        var accepted = list.GetProperty("documents").EnumerateArray().Single(row => string.Equals(row.GetProperty("number").GetString(), "2026-007", StringComparison.Ordinal));
        Assert.Equal("accepted", accepted.GetProperty("status").GetString());
        Assert.Equal(0, list.GetProperty("open_totals").GetArrayLength());
        Assert.Equal(JsonValueKind.Object, list.GetProperty("defaults").ValueKind);
    }
}
