// <copyright file="QuoteToInvoiceConverterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class QuoteToInvoiceConverterTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Convert_IssuesAnInvoiceFromTheQuoteLinesAndAcceptsTheQuote()
    {
        var quote = SalesFixtures.Quote();
        quote.SetTexts("quote notes", null);
        var items = new[] { SalesFixtures.Item(quote, "A", 0, 2m, 10m, 0m), SalesFixtures.Item(quote, "B", 1) };

        var outcome = await Converter().ConvertAsync(quote, items, CancellationToken.None);

        var invoice = Assert.Single(_invoices.Invoices.Added);
        Assert.Equal(invoice.Id, outcome.DocumentId);
        Assert.Equal(quote.Id, invoice.QuoteId);
        Assert.Equal("quote notes", invoice.Notes);
        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.Equal(2, _invoices.InvoiceItems.Added.Count);
        Assert.Equal("INV-2026-0001", outcome.Document.GetProperty("invoice_number").GetString());
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "invoiced_from_quote", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Convert_AQuoteAlreadyInvoicedIsRejected()
    {
        var quote = SalesFixtures.Quote();
        _invoices.AddInvoice().SetSources(quote.Id, null, null, null, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Converter().ConvertAsync(quote, [], CancellationToken.None));

        Assert.Contains(QuoteToInvoiceConverter.QuoteField, error.Errors.Keys);
    }

    [Fact]
    public async Task Convert_NullArguments_Throw()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().ConvertAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().ConvertAsync(SalesFixtures.Quote(), null!, CancellationToken.None));
    }

    private QuoteToInvoiceConverter Converter() => new(_invoices.Invoices, _invoices.Issuer, _invoices.Completion);
}
