// <copyright file="InvoiceJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceJournalPosterTests
{
    private static readonly DateOnly Date = new(2026, 6, 10);

    private readonly PostingHarness _harness = new();
    private readonly InMemoryRepository<Invoice> _invoices = new();
    private readonly InMemoryRepository<Tenant> _tenants = new();
    private readonly List<InvoiceItem> _items = [];

    [Fact]
    public async Task PostAsync_BooksTheReceivableTheRevenueAndTheOutputVat()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 100m, tax: 22m);
        Item(invoice, 100m);

        var entryId = await PostAsync(invoice);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.SalesInvoiceSource, invoice.Id, Date, "INV-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.StartsWith("AR-INV-", entry.EntryNumber, StringComparison.Ordinal);
        Assert.Equal((122m, -100m, -22m), (Net(accounts.Receivables), Net(accounts.Revenue), Net(accounts.OutputVat)));
        var receivable = _harness.Journals.Lines.Items.Single(l => l.AccountId == accounts.Receivables.Id);
        Assert.Equal((invoice.ContactId, "customer"), (receivable.PartnerId, receivable.PartnerType));
        var vat = _harness.Journals.Lines.Items.Single(l => l.AccountId == accounts.OutputVat.Id);
        Assert.Equal((22m, 100m, 22m, null), (vat.VatTaxAmount, vat.VatBaseAmount, vat.VatRatePercent, vat.VatTreatment));
        Assert.Single(_harness.Ledger.CustomerItems.Items);
        Assert.True(accounts.Receivables.IsReconciliationAccount);
    }

    [Fact]
    public async Task PostAsync_SpreadsTheVatOfARateOverItsLines()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 0.99m, tax: 0.22m);
        Item(invoice, 0.33m);
        Item(invoice, 0.33m);
        Item(invoice, 0.33m);

        _ = await PostAsync(invoice);

        var taxes = _harness.Journals.Lines.Items.Where(l => l.AccountId == accounts.OutputVat.Id).Select(l => l.CreditAmount).Order();
        Assert.Equal([0.07m, 0.07m, 0.08m], taxes);
    }

    [Fact]
    public async Task PostAsync_KeepsTheCompetencePeriodOfALine()
    {
        _ = Roles();
        var invoice = NewInvoice(net: 100m, tax: 0m);
        Item(invoice, 60m, rate: 0m);
        Item(invoice, 40m, rate: 0m).SetCompetencePeriod(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        _ = await PostAsync(invoice);

        var revenue = _harness.Journals.Lines.Items.Where(l => l.CreditAmount > 0m).OrderBy(l => l.CreditAmount).ToList();
        Assert.Equal([40m, 60m], revenue.Select(l => l.CreditAmount));
        Assert.Equal(new DateOnly(2026, 1, 1), revenue[0].CompetenceStartDate);
    }

    [Fact]
    public async Task PostAsync_BooksTheRoundingOfAFewCents()
    {
        _ = Roles();
        var invoice = NewInvoice(net: 100m, tax: 0m);
        Item(invoice, 99.98m, rate: 0m);

        _ = await PostAsync(invoice);

        Assert.Equal(-0.02m, Net(_harness.Account("6960")));
    }

    [Fact]
    public async Task PostAsync_RefusesALargerDifference()
    {
        _ = Roles();
        var invoice = NewInvoice(net: 100m, tax: 0m);
        Item(invoice, 98m, rate: 0m);

        await Assert.ThrowsAsync<RequestValidationException>(() => PostAsync(invoice));
    }

    [Fact]
    public async Task PostAsync_ADocumentWithoutLinesBooksItsTotals()
    {
        var accounts = Roles();

        _ = await PostAsync(NewInvoice(net: 100m, tax: 22m));

        Assert.Equal((122m, -100m, -22m), (Net(accounts.Receivables), Net(accounts.Revenue), Net(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_BooksTheStampDutyAndTheEnasarcoContribution()
    {
        var accounts = Roles();
        var invoice = NewInvoice(net: 1_000m, tax: 220m);
        invoice.SetFiscalOptions(stampDutyApplied: true, stampDutyCharged: false, enasarcoEnabled: true, "single_mandate");
        invoice.RecordStampDuty(2m);
        invoice.RecordEnasarco(1_000m, 8.75m, 87.50m);
        Item(invoice, 1_000m);

        _ = await PostAsync(invoice);

        Assert.Equal((87.50m, -2m, 2m), (Net(_harness.Account("6470")), Net(_harness.Account("2240")), Net(_harness.Account("6810"))));
        Assert.Equal((1_132.50m, -1_000m, -220m), (Net(accounts.Receivables), Net(accounts.Revenue), Net(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_AnItalianSplitPaymentKeepsTheVatForTheRegisterOnly()
    {
        var accounts = Roles();
        Italian();
        var invoice = NewInvoice(net: 100m, tax: 22m);
        invoice.SetFiscalFlags(Invoice.JurisdictionItaly, splitPayment: true, reverseCharge: false);
        Item(invoice, 100m);

        _ = await PostAsync(invoice);

        var splitAccount = _harness.Account("2205");
        Assert.Equal((100m, -100m, 0m), (Net(accounts.Receivables), Net(accounts.Revenue), Net(splitAccount)));
        Assert.Equal(VatTreatments.SplitPayment, _harness.Journals.Lines.Items.Single(l => l.AccountId == splitAccount.Id && l.CreditAmount > 0m).VatTreatment);
    }

    [Fact]
    public async Task PostAsync_ADownPaymentAndItsDeductionGoThroughTheCustomerAdvances()
    {
        _ = Roles();
        var deposit = NewInvoice(net: 30m, tax: 6.6m);
        deposit.MarkDeposit();
        Item(deposit, 30m);

        _ = await PostAsync(deposit);

        Assert.Equal(-30m, Net(_harness.Account("2160")));
    }

    [Fact]
    public async Task PostAsync_ACreditNoteBooksTheReturnTheVatAndTheReceivable()
    {
        var accounts = Roles();
        var note = NewInvoice(net: 100m, tax: 22m, type: InvoiceTypes.CreditNote);
        Item(note, 100m);

        _ = await PostAsync(note);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(JournalTypes.CreditNoteSource, entry.SourceDocumentType);
        Assert.Equal((-122m, 100m, 22m), (Net(accounts.Receivables), Net(_harness.Account("4090")), Net(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_ACreditNoteOfADepositGoesBackToTheAdvances()
    {
        _ = Roles();
        var deposit = NewInvoice(net: 100m, tax: 22m);
        deposit.MarkDeposit();
        _invoices.Items.Add(deposit);
        var note = NewInvoice(net: 100m, tax: 22m, type: InvoiceTypes.CreditNote);
        note.SetSources(null, null, null, null, deposit.Id);
        Item(note, 100m);

        _ = await PostAsync(note);

        Assert.Equal(100m, Net(_harness.Account("2160")));
    }

    [Fact]
    public async Task PostAsync_ASplitPaymentCreditNoteTakesBackOnlyTheNet()
    {
        var accounts = Roles();
        var note = NewInvoice(net: 100m, tax: 22m, type: InvoiceTypes.CreditNote);
        note.SetFiscalFlags(Invoice.JurisdictionItaly, splitPayment: true, reverseCharge: false);
        Item(note, 100m);

        _ = await PostAsync(note);

        Assert.Equal((-100m, 0m), (Net(accounts.Receivables), Net(_harness.Account("2205"))));
    }

    [Fact]
    public async Task PostAsync_ACreditNoteWithoutLinesUsesTheRateOfItsTotals()
    {
        var accounts = Roles();

        _ = await PostAsync(NewInvoice(net: 100m, tax: 22m, type: InvoiceTypes.CreditNote));

        Assert.Equal(22m, Net(accounts.OutputVat));
    }

    [Theory]
    [InlineData("TD16", "1400")]
    [InlineData("TD21", "6975")]
    public async Task PostAsync_ASelfInvoiceOnlyMovesTheVat(string documentType, string debitCode)
    {
        var accounts = Roles();
        var self = NewInvoice(net: 100m, tax: 22m);
        self.MarkSelfInvoice(documentType, Guid.NewGuid(), vatNature: null);
        Item(self, 100m);

        _ = await PostAsync(self);

        Assert.Equal((22m, -22m, 0m), (Net(_harness.Account(debitCode)), Net(accounts.OutputVat), Net(accounts.Receivables)));
    }

    [Fact]
    public async Task PostAsync_BooksNothingForAProformaARegularisationOrAnEmptyDocument()
    {
        _ = Roles();
        var self = NewInvoice(net: 100m, tax: 22m);
        self.MarkSelfInvoice("TD20", Guid.NewGuid(), vatNature: null);
        Item(self, 100m);

        Assert.Null(await PostAsync(NewInvoice(net: 100m, tax: 0m, type: InvoiceTypes.Proforma)));
        Assert.Null(await PostAsync(self));
        _items.Clear();
        Assert.Null(await PostAsync(NewInvoice(net: 0m, tax: 0m)));
        Assert.Null(await PostAsync(NewInvoice(net: 0m, tax: 0m, type: InvoiceTypes.CreditNote)));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksADocumentOnlyOnce()
    {
        _ = Roles();
        var invoice = NewInvoice(net: 100m, tax: 22m);

        var first = await PostAsync(invoice);
        var second = await PostAsync(invoice);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PrepareAsync_CreatesTheStandardAccountsBeforeAnythingIsBooked()
    {
        await Poster().PrepareAsync(NewInvoice(net: 100m, tax: 22m), [], CancellationToken.None);

        Assert.NotNull(_harness.Account("1100"));
        Assert.NotNull(_harness.Account("4000"));
        Assert.NotNull(_harness.Account("2200"));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RefusesADateWithoutAnOpenFiscalPeriod()
    {
        _ = Roles();
        var invoice = new Invoice(Guid.NewGuid(), "INV-9", InvoiceTypes.Standard, new DateOnly(2035, 1, 1), "EUR");
        invoice.SetTotals(100m, 0m, 100m, 0m, 100m);

        await Assert.ThrowsAsync<RequestValidationException>(() => PostAsync(invoice));
    }

    [Fact]
    public async Task PostAsync_RejectsNullArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PrepareAsync(NewInvoice(net: 1m, tax: 0m), null!, CancellationToken.None));
    }

    private static Invoice NewInvoice(decimal net, decimal tax, string type = InvoiceTypes.Standard)
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", type, Date, "EUR");
        invoice.SetTotals(net, 0m, net, tax, net + tax);
        invoice.SetDueDate(Date.AddDays(30));
        return invoice;
    }

    private InvoiceItem Item(Invoice invoice, decimal total, decimal rate = 22m)
    {
        var item = new InvoiceItem(invoice.Id, "Support", 1m, total, rate);
        item.SetAmounts(0m, total);
        item.SetPosition(_items.Count);
        _items.Add(item);
        return item;
    }

    private decimal Net(LedgerAccount account) => _harness.NetDebit(account);

    private void Italian()
    {
        var tenant = new Tenant("Studio", "studio", "IT", "EUR");
        _tenants.Items.Add(tenant);
        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns(tenant.Id);
    }

    private (LedgerAccount Revenue, LedgerAccount Receivables, LedgerAccount OutputVat) Roles() => (
        _harness.AddRole(PostingAccountRoles.SalesRevenue, "4100", LedgerAccountTypes.Revenue),
        _harness.AddRole(PostingAccountRoles.Receivables, "1200", LedgerAccountTypes.Asset),
        _harness.AddRole(PostingAccountRoles.OutputVat, "2201", LedgerAccountTypes.Liability));

    private Task<Guid?> PostAsync(Invoice invoice) =>
        Poster().PostAsync(invoice, [.. _items.Where(i => i.InvoiceId == invoice.Id)], CancellationToken.None);

    private InvoiceJournalPoster Poster() => new(
        _harness.Poster,
        _harness.Journals.Periods,
        new SalesInvoiceJournalLines(_harness.DefaultAccounts, _tenants, _harness.Ledger.TenantProvider.Object),
        new CreditNoteJournalLines(_harness.DefaultAccounts, _invoices),
        new SelfInvoiceJournalLines(_harness.DefaultAccounts));
}
