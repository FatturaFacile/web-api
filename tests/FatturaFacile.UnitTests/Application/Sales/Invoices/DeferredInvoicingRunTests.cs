// <copyright file="DeferredInvoicingRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class DeferredInvoicingRunTests
{
    private static readonly DateOnly UpTo = new(2026, 6, 30);

    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Run_InvoicesEachCustomerOnceAndEachCurrencySeparately()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var franc = _invoices.Sales.AddOrder("SO-2026-0001", SalesOrderStatus.Confirmed, first, currency: "CHF");
        _ = _invoices.AddRate("CHF", "EUR", SalesFixtures.Today, 1.05m);
        var a1 = _invoices.AddIssuedNote(first, number: "DDT-2026-0001", date: new DateOnly(2026, 6, 1));
        var a2 = _invoices.AddIssuedNote(first, number: "DDT-2026-0002", date: new DateOnly(2026, 6, 2));
        var a3 = _invoices.AddIssuedNote(first, franc.Id, "DDT-2026-0003", new DateOnly(2026, 6, 3));
        var b1 = _invoices.AddIssuedNote(second, number: "DDT-2026-0004", date: new DateOnly(2026, 6, 4));

        var result = await _invoices.DeferredRun.RunAsync(UpTo, null, BillingOverrides.None, CancellationToken.None);

        Assert.Empty(result.Errors);
        Assert.Equal(3, result.Invoices.Count);
        Assert.Equal([(first, "EUR", 20m), (first, "CHF", 10m), (second, "EUR", 10m)], result.Invoices.Select(i => (i.ContactId, i.Currency, i.TotalNet)));
        Assert.All(new[] { a1, a2, a3, b1 }, note => Assert.Equal(DeliveryNoteStatus.Invoiced, note.Status));
    }

    [Fact]
    public async Task Run_ARefusedGroupIsReportedWhileTheOthersAreInvoiced()
    {
        var failing = Guid.NewGuid();
        var working = Guid.NewGuid();
        var franc = _invoices.Sales.AddOrder("SO-2026-0001", SalesOrderStatus.Confirmed, failing, currency: "CHF");
        var refused = _invoices.AddIssuedNote(failing, franc.Id, "DDT-2026-0001", new DateOnly(2026, 6, 1));
        var fine = _invoices.AddIssuedNote(working, number: "DDT-2026-0002", date: new DateOnly(2026, 6, 2));

        var result = await _invoices.DeferredRun.RunAsync(UpTo, null, BillingOverrides.None, CancellationToken.None);

        var invoice = Assert.Single(result.Invoices);
        Assert.Equal(working, invoice.ContactId);
        var error = Assert.Single(result.Errors);
        Assert.Equal(failing, error.ContactId);
        Assert.Equal([refused.Id], error.DeliveryNoteIds);
        Assert.Contains("CHF/EUR", error.Message, StringComparison.Ordinal);
        Assert.Equal((DeliveryNoteStatus.Issued, DeliveryNoteStatus.Invoiced), (refused.Status, fine.Status));
    }

    [Fact]
    public async Task Run_AGroupWithNothingToInvoiceIsReportedWithTheValidationMessage()
    {
        var contact = Guid.NewGuid();
        var empty = _invoices.Delivery.AddNote("DDT-2026-0001", DeliveryNoteStatus.Issued, contact, date: new DateOnly(2026, 6, 1));

        var result = await _invoices.DeferredRun.RunAsync(UpTo, null, BillingOverrides.None, CancellationToken.None);

        Assert.Empty(result.Invoices);
        var error = Assert.Single(result.Errors);
        Assert.Equal(("Nothing left to invoice.", contact), (error.Message, error.ContactId));
        Assert.Equal([empty.Id], error.DeliveryNoteIds);
    }

    [Fact]
    public async Task Run_OnlyTheDispatchedUnbilledNotesUpToTheDateAreCollected()
    {
        var contact = Guid.NewGuid();
        var included = _invoices.AddIssuedNote(contact, number: "DDT-2026-0001", date: UpTo);
        var late = _invoices.AddIssuedNote(contact, number: "DDT-2026-0002", date: UpTo.AddDays(1));
        var draft = _invoices.Delivery.AddNote("DDT-2026-0003", DeliveryNoteStatus.Draft, contact, date: new DateOnly(2026, 6, 1));
        _ = _invoices.Delivery.AddNoteItem(draft);
        var invoiced = _invoices.Delivery.AddNote("DDT-2026-0004", DeliveryNoteStatus.Invoiced, contact, date: new DateOnly(2026, 6, 1));
        _ = _invoices.Delivery.AddNoteItem(invoiced);
        var billed = _invoices.AddIssuedNote(contact, number: "DDT-2026-0005", date: new DateOnly(2026, 6, 1));
        _invoices.AddInvoice().SetSources(null, null, billed.Id, null, null);

        var result = await _invoices.DeferredRun.RunAsync(UpTo, null, BillingOverrides.None, CancellationToken.None);

        var invoice = Assert.Single(result.Invoices);
        Assert.Equal(10m, invoice.TotalNet);
        Assert.Equal(DeliveryNoteStatus.Invoiced, included.Status);
        Assert.Equal(DeliveryNoteStatus.Issued, late.Status);
        Assert.Equal(DeliveryNoteStatus.Draft, draft.Status);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Run_CanBeLimitedToOneCustomer()
    {
        var wanted = Guid.NewGuid();
        var other = Guid.NewGuid();
        var mine = _invoices.AddIssuedNote(wanted, number: "DDT-2026-0001", date: new DateOnly(2026, 6, 1));
        var theirs = _invoices.AddIssuedNote(other, number: "DDT-2026-0002", date: new DateOnly(2026, 6, 1));

        var result = await _invoices.DeferredRun.RunAsync(UpTo, wanted, BillingOverrides.None, CancellationToken.None);

        Assert.Equal(wanted, Assert.Single(result.Invoices).ContactId);
        Assert.Equal((DeliveryNoteStatus.Invoiced, DeliveryNoteStatus.Issued), (mine.Status, theirs.Status));
    }

    [Fact]
    public async Task Run_InvoicesTheGroupsInOrderOfTheirOldestNote()
    {
        var late = Guid.NewGuid();
        var early = Guid.NewGuid();
        _ = _invoices.AddIssuedNote(late, number: "DDT-2026-0001", date: new DateOnly(2026, 6, 20));
        _ = _invoices.AddIssuedNote(early, number: "DDT-2026-0002", date: new DateOnly(2026, 6, 5));

        var result = await _invoices.DeferredRun.RunAsync(UpTo, null, BillingOverrides.None, CancellationToken.None);

        Assert.Equal([early, late], result.Invoices.Select(i => i.ContactId));
    }

    [Fact]
    public async Task Run_PassesTheOverridesToEveryInvoice()
    {
        _ = _invoices.AddIssuedNote(Guid.NewGuid(), number: "DDT-2026-0001", date: new DateOnly(2026, 6, 1));
        var overrides = new BillingOverrides
        {
            Date = new Optional<DateOnly?>(new DateOnly(2026, 7, 1)),
            DueDate = new Optional<DateOnly?>(new DateOnly(2026, 7, 31)),
        };

        var result = await _invoices.DeferredRun.RunAsync(UpTo, null, overrides, CancellationToken.None);

        var invoice = Assert.Single(result.Invoices);
        Assert.Equal((new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31)), (invoice.Date, invoice.DueDate));
    }

    [Fact]
    public async Task Run_WithNothingToInvoiceReturnsEmptyLists()
    {
        var result = await _invoices.DeferredRun.RunAsync(UpTo, null, BillingOverrides.None, CancellationToken.None);

        Assert.Empty(result.Invoices);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Run_NullOverrides_Throw() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.DeferredRun.RunAsync(UpTo, null, null!, CancellationToken.None));
}
