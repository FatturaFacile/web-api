// <copyright file="PurchaseReturnJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseReturnJournalPosterTests
{
    private static readonly DateOnly Today = new(2026, 6, 20);

    private readonly PostingHarness _harness = new();
    private readonly InMemoryRepository<PurchaseOrder> _orders = new();

    [Fact]
    public async Task PostAsync_DebitsThePayablesOfTheSupplierAndCreditsThePurchaseExpense()
    {
        var (payables, expense) = Roles();
        var purchaseReturn = Return(80m);

        var entryId = await Poster().PostAsync(purchaseReturn, document: null, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.VendorCreditNoteSource, purchaseReturn.Id, Today, "RET-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.Equal((80m, -80m), (_harness.NetDebit(payables), _harness.NetDebit(expense)));
        Assert.Equal(purchaseReturn.SupplierId, _harness.Journals.Lines.Items.Single(l => l.AccountId == payables.Id).PartnerId);
    }

    [Fact]
    public async Task PostAsync_DatesTheEntryOnTheLinkedCreditNote()
    {
        _ = Roles();
        var document = new PassiveInvoice(Guid.NewGuid(), "CN-1", new DateOnly(2026, 6, 5));

        _ = await Poster().PostAsync(Return(80m), document, CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 6, 5), Assert.Single(_harness.Journals.Entries.Items).PostingDate);
    }

    [Fact]
    public async Task PostAsync_LinksToTheEntryTheLinkedCreditNoteBookedItself()
    {
        var booked = Guid.NewGuid();
        var document = new PassiveInvoice(Guid.NewGuid(), "CN-1", new DateOnly(2026, 6, 5));
        document.LinkJournalEntry(booked);

        var entryId = await Poster().PostAsync(Return(80m), document, CancellationToken.None);

        Assert.Equal(booked, entryId);
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_UsesTheCurrencyOfThePurchaseOrder()
    {
        _ = Roles();
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", Today, "EUR");
        _orders.Items.Add(order);

        _ = await Poster().PostAsync(Return(80m, order.Id), null, CancellationToken.None);

        Assert.All(_harness.Journals.Lines.Items, l => Assert.Equal("EUR", l.Currency));
    }

    [Fact]
    public async Task PostAsync_BooksAReturnOnlyOnce()
    {
        _ = Roles();
        var purchaseReturn = Return(80m);

        var first = await Poster().PostAsync(purchaseReturn, null, CancellationToken.None);
        var second = await Poster().PostAsync(purchaseReturn, null, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksNothingForAReturnWithoutValue() =>
        Assert.Null(await Poster().PostAsync(Return(0m), null, CancellationToken.None));

    [Fact]
    public async Task PostAsync_RefusesWithoutThePayablesRole() =>
        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(Return(80m), null, CancellationToken.None));

    [Fact]
    public async Task PostAsync_RefusesWithoutThePurchaseExpenseRole()
    {
        _ = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(Return(80m), null, CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RejectsANullReturn() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, null, CancellationToken.None));

    private static PurchaseReturn Return(decimal total, Guid? orderId = null)
    {
        var purchaseReturn = new PurchaseReturn(orderId ?? Guid.NewGuid(), Guid.NewGuid(), "RET-1", Today, Guid.NewGuid());
        purchaseReturn.SetTotal(total);
        return purchaseReturn;
    }

    private (LedgerAccount Payables, LedgerAccount Expense) Roles() =>
        (_harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability), _harness.AddRole(PostingAccountRoles.PurchaseExpense, "6000", LedgerAccountTypes.Expense));

    private PurchaseReturnJournalPoster Poster()
    {
        var calendar = new Mock<ITenantCalendar>();
        calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
        var context = new FulfilmentContext(new Mock<IDocumentSequence>().Object, _harness.Ledger.TenantProvider.Object, _harness.Ledger.Clock.Object, _harness.Ledger.CurrentUser.Object, calendar.Object);
        return new PurchaseReturnJournalPoster(_harness.Poster, _harness.Journals.PostingAccounts, _orders, context);
    }
}
