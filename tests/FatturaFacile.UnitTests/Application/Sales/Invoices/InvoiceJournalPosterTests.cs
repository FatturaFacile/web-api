// <copyright file="InvoiceJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceJournalPosterTests
{
    private static readonly DateOnly Date = new(2026, 6, 10);

    private readonly PostingHarness _harness = new();
    private readonly InMemoryRepository<InvoiceItem> _items = new();

    [Fact]
    public async Task PostAsync_BooksTheStampDutyAndTheEnasarcoContribution()
    {
        var accounts = Roles();
        var enasarco = _harness.Ledger.AddAccount(InvoiceFiscalAccounts.EnasarcoExpenseCode, type: LedgerAccountTypes.Expense);
        var payable = _harness.Ledger.AddAccount(InvoiceFiscalAccounts.StampDutyPayableCode, type: LedgerAccountTypes.Liability);
        var absorbed = _harness.Ledger.AddAccount(InvoiceFiscalAccounts.StampDutyExpenseCode, type: LedgerAccountTypes.Expense);
        var invoice = NewInvoice(net: 1_000m, tax: 220m);
        invoice.SetFiscalOptions(stampDutyApplied: true, stampDutyCharged: false, enasarcoEnabled: true, "single_mandate");
        invoice.RecordStampDuty(2m);
        invoice.RecordEnasarco(1_000m, 8.75m, 87.50m);
        Item(invoice, 1_000m);

        _ = await Poster().PostAsync(invoice, CancellationToken.None);

        Assert.Equal((87.50m, -2m, 2m), (_harness.NetDebit(enasarco), _harness.NetDebit(payable), _harness.NetDebit(absorbed)));
        Assert.Equal((1_132.50m, -1_000m, -220m), (_harness.NetDebit(accounts.Receivables), _harness.NetDebit(accounts.Revenue), _harness.NetDebit(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_DebitsTheReceivablesAndCreditsTheRevenueAndTheOutputVat()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 100m, tax: 22m);
        Item(invoice, 100m);

        var entryId = await Poster().PostAsync(invoice, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.SalesInvoiceSource, invoice.Id, Date, "INV-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.Equal((122m, -100m, -22m), (_harness.NetDebit(accounts.Receivables), _harness.NetDebit(accounts.Revenue), _harness.NetDebit(accounts.OutputVat)));
        var receivable = _harness.Journals.Lines.Items.Single(l => l.AccountId == accounts.Receivables.Id);
        Assert.Equal((invoice.ContactId, "customer"), (receivable.PartnerId, receivable.PartnerType));
        Assert.Single(_harness.Ledger.CustomerItems.Items);
    }

    [Fact]
    public async Task PostAsync_BooksOneRevenueLinePerDocumentLineWithItsCompetence()
    {
        _ = Roles();
        var invoice = NewInvoice(net: 100m, tax: 0m);
        Item(invoice, 60m);
        var second = Item(invoice, 40m);
        second.SetCompetencePeriod(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        _ = await Poster().PostAsync(invoice, CancellationToken.None);

        var revenue = _harness.Journals.Lines.Items.Where(l => l.CreditAmount > 0m).OrderBy(l => l.LineNumber).ToList();
        Assert.Equal([60m, 40m], revenue.Select(l => l.CreditAmount));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (revenue[1].CompetenceStartDate, revenue[1].CompetenceEndDate));
    }

    [Fact]
    public async Task PostAsync_AddsTheDifferenceBetweenTheLinesAndTheNetToTheRevenue()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 100m, tax: 0m);
        Item(invoice, 98m);

        _ = await Poster().PostAsync(invoice, CancellationToken.None);

        Assert.Equal((100m, -100m), (_harness.NetDebit(accounts.Receivables), _harness.NetDebit(accounts.Revenue)));
    }

    [Fact]
    public async Task PostAsync_TakesTheExcessOfTheLinesOffTheRevenue()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 100m, tax: 0m);
        Item(invoice, 102m);

        _ = await Poster().PostAsync(invoice, CancellationToken.None);

        Assert.Equal((100m, -100m), (_harness.NetDebit(accounts.Receivables), _harness.NetDebit(accounts.Revenue)));
    }

    [Fact]
    public async Task PostAsync_ADocumentWithoutLinesBooksItsNetOnTheRevenue()
    {
        var accounts = Roles();

        _ = await Poster().PostAsync(NewInvoice(net: 100m, tax: 22m), CancellationToken.None);

        Assert.Equal((122m, -100m), (_harness.NetDebit(accounts.Receivables), _harness.NetDebit(accounts.Revenue)));
    }

    [Fact]
    public async Task PostAsync_ACreditNoteBooksTheMirrorImage()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 100m, tax: 22m, type: InvoiceTypes.CreditNote);
        Item(invoice, 100m);

        _ = await Poster().PostAsync(invoice, CancellationToken.None);

        Assert.Equal(JournalTypes.CreditNoteSource, Assert.Single(_harness.Journals.Entries.Items).SourceDocumentType);
        Assert.Equal((-122m, 100m, 22m), (_harness.NetDebit(accounts.Receivables), _harness.NetDebit(accounts.Revenue), _harness.NetDebit(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_ASplitPaymentDocumentIsOwedNetOfTheVat()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 100m, tax: 22m);
        invoice.SetFiscalFlags(Invoice.JurisdictionItaly, splitPayment: true, reverseCharge: false);

        _ = await Poster().PostAsync(invoice, CancellationToken.None);

        Assert.Equal((100m, -100m, 0m), (_harness.NetDebit(accounts.Receivables), _harness.NetDebit(accounts.Revenue), _harness.NetDebit(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_BooksNothingForAProformaASelfInvoiceOrAnEmptyDocument()
    {
        _ = Roles();
        var self = NewInvoice(net: 100m, tax: 0m);
        self.MarkSelfInvoice("TD16", Guid.NewGuid(), vatNature: null);

        Assert.Null(await Poster().PostAsync(NewInvoice(net: 100m, tax: 0m, type: InvoiceTypes.Proforma), CancellationToken.None));
        Assert.Null(await Poster().PostAsync(self, CancellationToken.None));
        Assert.Null(await Poster().PostAsync(NewInvoice(net: 0m, tax: 0m), CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksADocumentOnlyOnce()
    {
        _ = Roles();
        var invoice = NewInvoice(net: 100m, tax: 22m);

        var first = await Poster().PostAsync(invoice, CancellationToken.None);
        var second = await Poster().PostAsync(invoice, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Theory]
    [InlineData(PostingAccountRoles.SalesRevenue)]
    [InlineData(PostingAccountRoles.Receivables)]
    [InlineData(PostingAccountRoles.OutputVat)]
    public async Task PostAsync_RefusesAMissingRoleAccount(string missing)
    {
        _ = Roles(except: missing);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(NewInvoice(net: 100m, tax: 22m), CancellationToken.None));

        Assert.Contains(missing, Assert.Single(error.Errors["ledger"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task PostAsync_RefusesADateWithoutAnOpenFiscalPeriod()
    {
        _ = Roles();
        var invoice = new Invoice(Guid.NewGuid(), "INV-9", InvoiceTypes.Standard, new DateOnly(2035, 1, 1), "EUR");
        invoice.SetTotals(100m, 0m, 100m, 0m, 100m);

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RejectsANullDocument() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, CancellationToken.None));

    private static Invoice NewInvoice(decimal net, decimal tax, string type = InvoiceTypes.Standard)
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", type, Date, "EUR");
        invoice.SetTotals(net, 0m, net, tax, net + tax);
        invoice.SetDueDate(Date.AddDays(30));
        return invoice;
    }

    private InvoiceItem Item(Invoice invoice, decimal total)
    {
        var item = new InvoiceItem(invoice.Id, "Support", 1m, total, 22m);
        item.SetAmounts(0m, total);
        _items.Items.Add(item);
        return item;
    }

    private (LedgerAccount Revenue, LedgerAccount Receivables, LedgerAccount OutputVat) Roles(string? except = null)
    {
        LedgerAccount Add(string role, string code, string type) =>
            string.Equals(role, except, StringComparison.Ordinal) ? _harness.Ledger.AddAccount(code, type: type) : _harness.AddRole(role, code, type);

        return (
            Add(PostingAccountRoles.SalesRevenue, "4100", LedgerAccountTypes.Revenue),
            Add(PostingAccountRoles.Receivables, "1200", LedgerAccountTypes.Asset),
            Add(PostingAccountRoles.OutputVat, "2200", LedgerAccountTypes.Liability));
    }

    private InvoiceJournalPoster Poster() => new(
        _harness.Poster,
        _harness.Journals.PostingAccounts,
        _items,
        new InvoiceFiscalAccounts(_harness.Ledger.Accounts, new Mock<IUnitOfWork>().Object));
}
