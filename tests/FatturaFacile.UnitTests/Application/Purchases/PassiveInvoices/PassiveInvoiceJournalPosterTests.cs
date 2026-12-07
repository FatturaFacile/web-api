// <copyright file="PassiveInvoiceJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.PassiveInvoices;

public sealed class PassiveInvoiceJournalPosterTests
{
    private static readonly DateOnly InvoiceDate = new(2026, 6, 10);
    private static readonly DateOnly Today = new(2026, 6, 20);

    private readonly PostingHarness _harness = new();

    [Fact]
    public async Task PostAsync_DebitsTheCostAndTheInputVatAndCreditsThePayablesOfTheSupplier()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 22m);
        var lines = new List<PassiveInvoiceLine> { Line(invoice, 100m) };

        var entryId = await Poster().PostAsync(invoice, lines, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.VendorInvoiceSource, invoice.Id, InvoiceDate, "FT-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.Equal((100m, 22m, -122m), (_harness.NetDebit(accounts.Expense), _harness.NetDebit(accounts.InputVat), _harness.NetDebit(accounts.Payables)));
        var payable = _harness.Journals.Lines.Items.Single(l => l.AccountId == accounts.Payables.Id);
        Assert.Equal((invoice.SupplierId, "supplier"), (payable.PartnerId, payable.PartnerType));
        Assert.Single(_harness.Ledger.SupplierItems.Items);
    }

    [Fact]
    public async Task PostAsync_UsesTheCostAccountOfTheLineAndFallsBackWhenItIsNotInTheChart()
    {
        var accounts = Roles();
        var chosen = _harness.Ledger.AddAccount("6100", type: LedgerAccountTypes.Expense);
        var invoice = Invoice(net: 150m, tax: 0m);
        var known = Line(invoice, 100m);
        known.SetCostAccount(chosen.Id, PassiveInvoiceStatuses.CostSourceManual);
        var unknown = Line(invoice, 50m);
        unknown.SetCostAccount(Guid.NewGuid(), PassiveInvoiceStatuses.CostSourceManual);

        _ = await Poster().PostAsync(invoice, [known, unknown], CancellationToken.None);

        Assert.Equal((100m, 50m), (_harness.NetDebit(chosen), _harness.NetDebit(accounts.Expense)));
    }

    [Fact]
    public async Task PostAsync_UsesTheCostAccountOfTheDocumentForLinesWithoutOne()
    {
        _ = Roles();
        var chosen = _harness.Ledger.AddAccount("6100", type: LedgerAccountTypes.Expense);
        var invoice = Invoice(net: 100m, tax: 0m);
        invoice.SetCostAccount(chosen.Id, PassiveInvoiceStatuses.CostSourceManual);

        _ = await Poster().PostAsync(invoice, [Line(invoice, 100m)], CancellationToken.None);

        Assert.Equal(100m, _harness.NetDebit(chosen));
    }

    [Fact]
    public async Task PostAsync_CarriesTheCompetenceOfTheLine()
    {
        _ = Roles();
        var invoice = Invoice(net: 100m, tax: 0m);
        var line = Line(invoice, 100m);
        line.SetCompetence(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        _ = await Poster().PostAsync(invoice, [line], CancellationToken.None);

        var booked = _harness.Journals.Lines.Items.Single(l => l.DebitAmount == 100m);
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (booked.CompetenceStartDate, booked.CompetenceEndDate));
    }

    [Fact]
    public async Task PostAsync_ACreditNoteBooksTheMirrorImage()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 22m, creditNote: true);

        _ = await Poster().PostAsync(invoice, [Line(invoice, 100m)], CancellationToken.None);

        Assert.Equal(JournalTypes.VendorCreditNoteSource, Assert.Single(_harness.Journals.Entries.Items).SourceDocumentType);
        Assert.Equal((-100m, -22m, 122m), (_harness.NetDebit(accounts.Expense), _harness.NetDebit(accounts.InputVat), _harness.NetDebit(accounts.Payables)));
    }

    [Fact]
    public async Task PostAsync_TheSplitPaymentVatGoesToTheRevenueOfficeAndNotToTheSupplier()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 22m, split: 22m);

        _ = await Poster().PostAsync(invoice, [Line(invoice, 100m)], CancellationToken.None);

        Assert.Equal((-100m, -22m), (_harness.NetDebit(accounts.Payables), _harness.NetDebit(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_ACreditNoteWithSplitPaymentVatMirrorsIt()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 22m, split: 22m, creditNote: true);

        _ = await Poster().PostAsync(invoice, [Line(invoice, 100m)], CancellationToken.None);

        Assert.Equal((100m, 22m), (_harness.NetDebit(accounts.Payables), _harness.NetDebit(accounts.OutputVat)));
    }

    [Fact]
    public async Task PostAsync_BooksTheStampDutyAndTheRoundingOnTheCostAccount()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 0m, stamp: 2m);

        _ = await Poster().PostAsync(invoice, [Line(invoice, 100m)], CancellationToken.None);

        Assert.Equal((102m, -102m), (_harness.NetDebit(accounts.Expense), _harness.NetDebit(accounts.Payables)));
    }

    [Fact]
    public async Task PostAsync_ANetBelowTheLinesIsTakenOffTheCostAccount()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 99m, tax: 0m);

        _ = await Poster().PostAsync(invoice, [Line(invoice, 100m)], CancellationToken.None);

        Assert.Equal((99m, -99m), (_harness.NetDebit(accounts.Expense), _harness.NetDebit(accounts.Payables)));
    }

    [Fact]
    public async Task PostAsync_ADocumentWithoutLinesBooksItsNetOnTheDefaultExpense()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 80m, tax: 0m);

        _ = await Poster().PostAsync(invoice, [], CancellationToken.None);

        Assert.Equal((80m, -80m), (_harness.NetDebit(accounts.Expense), _harness.NetDebit(accounts.Payables)));
    }

    [Fact]
    public async Task PostAsync_BooksNothingForAnEmptyDocument()
    {
        _ = Roles();
        var invoice = Invoice(net: 0m, tax: 0m);

        Assert.Null(await Poster().PostAsync(invoice, [], CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksADocumentOnlyOnce()
    {
        _ = Roles();
        var invoice = Invoice(net: 100m, tax: 22m);
        PassiveInvoiceLine[] lines = [Line(invoice, 100m)];

        var first = await Poster().PostAsync(invoice, lines, CancellationToken.None);
        var second = await Poster().PostAsync(invoice, lines, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Theory]
    [InlineData(PostingAccountRoles.PurchaseExpense)]
    [InlineData(PostingAccountRoles.InputVat)]
    [InlineData(PostingAccountRoles.Payables)]
    [InlineData(PostingAccountRoles.OutputVat)]
    public async Task PostAsync_RefusesAMissingRoleAccount(string missing)
    {
        _ = Roles(except: missing);
        var invoice = Invoice(net: 100m, tax: 22m, split: 22m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, [Line(invoice, 100m)], CancellationToken.None));

        Assert.Contains(missing, Assert.Single(error.Errors["ledger"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task PostAsync_RefusesADateWithoutAnOpenFiscalPeriod()
    {
        _ = Roles();
        var invoice = new PassiveInvoice(Guid.NewGuid(), "FT-9", new DateOnly(2035, 1, 1));
        invoice.SetAmounts(100m, 100m, 0m, 0m, 0m, 0m);

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(invoice, [], CancellationToken.None));
    }

    [Fact]
    public async Task ReclassifyAsync_MovesTheLineFromTheOldToTheNewCostAccount()
    {
        var accounts = Roles();
        var target = _harness.Ledger.AddAccount("6100", type: LedgerAccountTypes.Expense);
        var invoice = Invoice(net: 100m, tax: 0m);
        var line = Line(invoice, 100m);
        invoice.LinkJournalEntry((await Poster().PostAsync(invoice, [line], CancellationToken.None))!.Value);

        var entryId = await Poster().ReclassifyAsync(invoice, [(line, accounts.Expense.Id)], target.Id, CancellationToken.None);

        var entry = _harness.Journals.Entries.Items.Single(e => e.Id == entryId);
        Assert.Equal((JournalTypes.PassiveInvoiceReclassificationSource, "FT-1", Today), (entry.SourceDocumentType, entry.DocumentNumber, entry.PostingDate));
        Assert.Equal((100m, 0m), (_harness.NetDebit(target), _harness.NetDebit(accounts.Expense)));
    }

    [Fact]
    public async Task ReclassifyAsync_ACreditNoteMovesTheCreditSide()
    {
        var accounts = Roles();
        var target = _harness.Ledger.AddAccount("6100", type: LedgerAccountTypes.Expense);
        var invoice = Invoice(net: 100m, tax: 0m, creditNote: true);
        var line = Line(invoice, 100m);
        invoice.LinkJournalEntry((await Poster().PostAsync(invoice, [line], CancellationToken.None))!.Value);

        _ = await Poster().ReclassifyAsync(invoice, [(line, accounts.Expense.Id)], target.Id, CancellationToken.None);

        Assert.Equal(-100m, _harness.NetDebit(target));
    }

    [Fact]
    public async Task ReclassifyAsync_AnOldAccountThatLeftTheChartIsTakenFromTheDefaultExpense()
    {
        var accounts = Roles();
        var target = _harness.Ledger.AddAccount("6100", type: LedgerAccountTypes.Expense);
        var invoice = Invoice(net: 100m, tax: 0m);
        var line = Line(invoice, 100m);
        invoice.LinkJournalEntry((await Poster().PostAsync(invoice, [line], CancellationToken.None))!.Value);

        _ = await Poster().ReclassifyAsync(invoice, [(line, Guid.NewGuid())], target.Id, CancellationToken.None);

        Assert.Equal((100m, 0m), (_harness.NetDebit(target), _harness.NetDebit(accounts.Expense)));
    }

    [Fact]
    public async Task ReclassifyAsync_BooksNothingWhenTheDocumentIsNotPosted()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 0m);

        Assert.Null(await Poster().ReclassifyAsync(invoice, [(Line(invoice, 100m), accounts.Expense.Id)], Guid.NewGuid(), CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task ReclassifyAsync_BooksNothingWhenNothingMoves()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 0m);
        var line = Line(invoice, 100m);
        invoice.LinkJournalEntry(Guid.NewGuid());
        var empty = Line(invoice, 0m);

        Assert.Null(await Poster().ReclassifyAsync(invoice, [(line, accounts.Expense.Id), (empty, null)], accounts.Expense.Id, CancellationToken.None));
    }

    [Fact]
    public async Task ReclassifyAsync_RefusesANewAccountThatIsNotInTheChart()
    {
        var accounts = Roles();
        var invoice = Invoice(net: 100m, tax: 0m);
        var line = Line(invoice, 100m);
        invoice.LinkJournalEntry(Guid.NewGuid());

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().ReclassifyAsync(invoice, [(line, accounts.Expense.Id)], Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task Methods_RejectNullArguments()
    {
        var invoice = Invoice(net: 100m, tax: 0m);

        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(invoice, null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().ReclassifyAsync(null!, [], Guid.NewGuid(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().ReclassifyAsync(invoice, null!, Guid.NewGuid(), CancellationToken.None));
    }

    private static PassiveInvoice Invoice(decimal net, decimal tax, decimal split = 0m, decimal stamp = 0m, bool creditNote = false)
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "FT-1", InvoiceDate);
        invoice.SetKind(creditNote ? PassiveInvoiceStatuses.CreditNoteDocumentType : PassiveInvoiceStatuses.InvoiceDocumentType, "EUR");
        invoice.SetTerms(InvoiceDate.AddDays(30), exchangeRate: null);
        invoice.SetAmounts(net + tax + stamp, net, tax, split, stamp, 0m);
        return invoice;
    }

    private static PassiveInvoiceLine Line(PassiveInvoice invoice, decimal total) =>
        new(invoice.Id, 1, "Rent", total, total, 22m);

    private (LedgerAccount Expense, LedgerAccount InputVat, LedgerAccount OutputVat, LedgerAccount Payables) Roles(string? except = null)
    {
        LedgerAccount Add(string role, string code, string type) =>
            string.Equals(role, except, StringComparison.Ordinal) ? _harness.Ledger.AddAccount(code, type: type) : _harness.AddRole(role, code, type);

        return (
            Add(PostingAccountRoles.PurchaseExpense, "6000", LedgerAccountTypes.Expense),
            Add(PostingAccountRoles.InputVat, "1170", LedgerAccountTypes.Asset),
            Add(PostingAccountRoles.OutputVat, "2200", LedgerAccountTypes.Liability),
            Add(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability));
    }

    private PassiveInvoiceJournalPoster Poster()
    {
        var calendar = new Mock<ITenantCalendar>();
        calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Today);
        return new PassiveInvoiceJournalPoster(_harness.Poster, _harness.Journals.PostingAccounts, _harness.Ledger.Accounts, calendar.Object);
    }
}
