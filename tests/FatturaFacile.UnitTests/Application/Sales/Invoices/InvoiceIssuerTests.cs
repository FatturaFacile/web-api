// <copyright file="InvoiceIssuerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceIssuerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Issue_NumbersPostsAndStoresTheDocumentWithItsLines()
    {
        var contact = Guid.NewGuid();
        var configured = false;
        _ = _invoices.AddRate("CHF", "EUR", new DateOnly(2026, 3, 1), 1.05m);

        var invoice = await _invoices.Issuer.IssueAsync(
            contact,
            InvoiceTypes.Standard,
            new DateOnly(2026, 3, 1),
            "CHF",
            created =>
            {
                configured = true;
                created.SetNotes("hello");
            },
            [new InvoiceLineDraft("A", 2m, 50m, 0m), new InvoiceLineDraft("B", 1m, 100m, 10m, 10m)],
            CancellationToken.None);

        Assert.True(configured);
        Assert.Equal("INV-2026-0001", invoice.InvoiceNumber);
        Assert.Equal((2026, 1), (invoice.FiscalYear, invoice.SequentialNumber));
        Assert.Equal(InvoiceStatuses.Posted, invoice.Status);
        Assert.Equal(_invoices.UserId, invoice.PostedBy);
        Assert.Equal(DeliveryNoteHarness.LocalNow, invoice.PostedAt);
        Assert.Equal(("CHF", "hello", contact), (invoice.Currency, invoice.Notes, invoice.ContactId));
        Assert.Equal((190m, 9m, 199m), (invoice.TotalNet, invoice.TotalTax, invoice.TotalGross));
        Assert.Same(invoice, Assert.Single(_invoices.Invoices.Added));
        Assert.Equal([0, 1], _invoices.InvoiceItems.Added.Select(i => i.Position));
    }

    [Fact]
    public async Task Issue_AProformaStaysADraftOnItsOwnSeries()
    {
        var invoice = await _invoices.Issuer.IssueAsync(
            Guid.NewGuid(),
            InvoiceTypes.Proforma,
            SalesFixtures.Today,
            "EUR",
            _ => { },
            [new InvoiceLineDraft("A", 1m, 10m, 22m)],
            CancellationToken.None);

        Assert.Equal("PRO-2026-0001", invoice.InvoiceNumber);
        Assert.Equal(InvoiceStatuses.Draft, invoice.Status);
        Assert.Null(invoice.PostedAt);
    }

    [Fact]
    public async Task Issue_ACreditNoteWithinTheInvoiceTotalIsPosted()
    {
        var original = _invoices.AddInvoice(posted: true, gross: 122m);
        var earlier = _invoices.AddInvoice("CN-1", InvoiceTypes.CreditNote, posted: true, gross: 50m);
        earlier.SetSources(null, null, null, null, original.Id);

        var credit = await IssueCreditNoteAsync(original.Id, unitPrice: 60m, taxRate: 20m);

        Assert.Equal(InvoiceStatuses.Posted, credit.Status);
        Assert.Equal(72m, credit.TotalGross);
    }

    [Fact]
    public async Task Issue_ACreditNoteBeyondTheInvoiceTotalIsRejected()
    {
        var original = _invoices.AddInvoice(posted: true, gross: 122m);
        var earlier = _invoices.AddInvoice("CN-1", InvoiceTypes.CreditNote, posted: true, gross: 100m);
        earlier.SetSources(null, null, null, null, original.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => IssueCreditNoteAsync(original.Id, unitPrice: 30m, taxRate: 0m));

        Assert.Contains(InvoiceIssuer.CreditNoteField, error.Errors.Keys);
    }

    [Fact]
    public async Task Issue_ACreditNoteOfAnUnknownInvoiceSkipsTheCheck()
    {
        var credit = await IssueCreditNoteAsync(Guid.NewGuid(), unitPrice: 5000m, taxRate: 0m);

        Assert.Equal(InvoiceStatuses.Posted, credit.Status);
    }

    [Fact]
    public async Task Issue_ACreditNoteWithoutRelatedInvoiceSkipsTheCheck()
    {
        var credit = await _invoices.Issuer.IssueAsync(
            Guid.NewGuid(),
            InvoiceTypes.CreditNote,
            SalesFixtures.Today,
            "EUR",
            _ => { },
            [new InvoiceLineDraft("A", 1m, 10m, 0m)],
            CancellationToken.None);

        Assert.Equal("CN-2026-0001", credit.InvoiceNumber);
    }

    [Fact]
    public async Task Issue_NullArguments_Throw()
    {
        IReadOnlyList<InvoiceLineDraft> none = [];

        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Issuer.IssueAsync(Guid.NewGuid(), null!, SalesFixtures.Today, "EUR", _ => { }, none, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Issuer.IssueAsync(Guid.NewGuid(), InvoiceTypes.Standard, SalesFixtures.Today, null!, _ => { }, none, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Issuer.IssueAsync(Guid.NewGuid(), InvoiceTypes.Standard, SalesFixtures.Today, "EUR", null!, none, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Issuer.IssueAsync(Guid.NewGuid(), InvoiceTypes.Standard, SalesFixtures.Today, "EUR", _ => { }, null!, CancellationToken.None));
    }

    [Fact]
    public async Task TodayAndDue_IsTodayAndThirtyDaysLater()
    {
        var (today, due) = await _invoices.Issuer.TodayAndDueAsync(CancellationToken.None);

        Assert.Equal(SalesFixtures.Today, today);
        Assert.Equal(SalesFixtures.Today.AddDays(30), due);
    }

    private Task<Invoice> IssueCreditNoteAsync(Guid relatedId, decimal unitPrice, decimal taxRate) =>
        _invoices.Issuer.IssueAsync(
            Guid.NewGuid(),
            InvoiceTypes.CreditNote,
            SalesFixtures.Today,
            "EUR",
            created => created.SetSources(null, null, null, null, relatedId),
            [new InvoiceLineDraft("Credit", 1m, unitPrice, taxRate)],
            CancellationToken.None);
}
