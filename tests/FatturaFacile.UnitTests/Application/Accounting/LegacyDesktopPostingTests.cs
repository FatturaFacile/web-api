// <copyright file="LegacyDesktopPostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Features.Assets;
using FatturaFacile.Application.Features.Purchasing;
using FatturaFacile.Application.Features.Taxation;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Accounting;

/// <summary>
/// The desktop postings (supplier invoice, depreciation, VAT return, bank payment) book into the module journal.
/// </summary>
public sealed class LegacyDesktopPostingTests : IDisposable
{
    private static readonly DateTime Day = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Unspecified);

    private readonly DesktopStore _store = new();

    [Fact]
    public async Task PurchaseInvoice_BooksTheVendorInvoiceEntryAndLinksIt()
    {
        var invoice = AddInvoice(net: 100m, vat: 20m, deductibleVat: 20m);
        var handler = new PostPurchaseInvoiceCommandHandler(_store, _store.Writer);

        var posted = await handler.Handle(new PostPurchaseInvoiceCommand(invoice.Id), CancellationToken.None);

        var entry = Assert.Single(_store.Posting.Journals.Entries.Items);
        Assert.True(posted);
        Assert.Equal(("Posted", entry.Id), (invoice.Status, invoice.JournalEntryId));
        Assert.Equal((JournalTypes.VendorInvoiceSource, invoice.Id, "F-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.DocumentNumber));
        Assert.Equal((120m, 120m), (_store.Posting.Journals.Lines.Items.Sum(l => l.DebitAmount), _store.Posting.Journals.Lines.Items.Sum(l => l.CreditAmount)));
        Assert.Equal(120m, -_store.Posting.NetDebit(_store.Posting.Account(StandardAccount.Payables.Code)));
    }

    [Fact]
    public async Task PurchaseInvoice_UsesTheAccountTheTenantChoseForTheRole()
    {
        var chosen = _store.Posting.AddRole(PostingAccountRoles.Payables, "2999", LedgerAccountTypes.Liability);
        var invoice = AddInvoice(net: 100m, vat: 0m, deductibleVat: 0m);

        _ = await new PostPurchaseInvoiceCommandHandler(_store, _store.Writer).Handle(new PostPurchaseInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.Equal(-100m, _store.Posting.NetDebit(chosen));
    }

    [Fact]
    public async Task PurchaseInvoice_IgnoresMissingAndAlreadyPostedInvoices()
    {
        var invoice = AddInvoice(net: 10m, vat: 0m, deductibleVat: 0m);
        invoice.Status = "Posted";
        var handler = new PostPurchaseInvoiceCommandHandler(_store, _store.Writer);

        Assert.False(await handler.Handle(new PostPurchaseInvoiceCommand(Guid.NewGuid()), CancellationToken.None));
        Assert.False(await handler.Handle(new PostPurchaseInvoiceCommand(invoice.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        Assert.Empty(_store.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task Depreciation_BooksOneEntryPerAssetAndYear()
    {
        var asset = AddAsset();
        var handler = new PostDepreciationCommandHandler(_store, _store.Writer);

        var first = await handler.Handle(new PostDepreciationCommand(2026), CancellationToken.None);
        var repeated = await handler.Handle(new PostDepreciationCommand(2026), CancellationToken.None);

        var row = Assert.Single(_store.Typed<FixedAssetDepreciation>().Items);
        var entry = Assert.Single(_store.Posting.Journals.Entries.Items);
        Assert.Equal((1, 0), (first, repeated));
        Assert.Equal((JournalTypes.FixedAssetDepreciationSource, row.Id, entry.Id), (entry.SourceDocumentType, entry.SourceDocumentId, row.JournalEntryId));
        Assert.Equal((new DateOnly(2026, 12, 31), 100m), (entry.PostingDate, _store.Posting.NetDebit(_store.Posting.Account(StandardAccount.Depreciation.Code))));
        Assert.Equal(asset.Id, row.FixedAssetId);
    }

    [Fact]
    public async Task Depreciation_BooksTheFollowingYearAsAnotherEntryAndUsesTheAssetAccounts()
    {
        var asset = AddAsset();
        var expense = _store.Posting.Ledger.AddAccount("6801", type: LedgerAccountTypes.Expense);
        var accumulated = _store.Posting.Ledger.AddAccount("1510");
        asset.DepreciationAccountId = expense.Id;
        asset.AccumulatedAccountId = accumulated.Id;
        asset.AcquisitionDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var handler = new PostDepreciationCommandHandler(_store, _store.Writer);

        _ = await handler.Handle(new PostDepreciationCommand(2026), CancellationToken.None);

        Assert.Equal((100m, -100m), (_store.Posting.NetDebit(expense), _store.Posting.NetDebit(accumulated)));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task VatReturn_BooksTheSettlementEntryAndFinalisesTheReturn()
    {
        var vatReturn = new VatReturn { PeriodFrom = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Unspecified), PeriodTo = new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Unspecified), InputVat = 50m };
        _store.Typed<VatReturn>().Items.Add(vatReturn);
        var handler = new FinalizeVatReturnCommandHandler(_store, _store.Writer);

        var done = await handler.Handle(new FinalizeVatReturnCommand(vatReturn.Id), CancellationToken.None);

        var entry = Assert.Single(_store.Posting.Journals.Entries.Items);
        Assert.True(done);
        Assert.Equal(("Final", JournalTypes.VatReturnSource, vatReturn.Id), (vatReturn.Status, entry.SourceDocumentType, entry.SourceDocumentId));
        Assert.Equal(50m, _store.Posting.NetDebit(_store.Posting.Account(StandardAccount.OutputVat.Code)));
        Assert.Equal(-50m, _store.Posting.NetDebit(_store.Posting.Account(StandardAccount.InputVat.Code)));
    }

    [Fact]
    public async Task VatReturn_WithoutVatBooksNothingAndRefusesMissingOrFinalReturns()
    {
        var empty = new VatReturn { PeriodTo = Day, InputVat = 0m };
        var final = new VatReturn { Status = "Final", InputVat = 10m };
        _store.Typed<VatReturn>().Items.Add(empty);
        _store.Typed<VatReturn>().Items.Add(final);
        var handler = new FinalizeVatReturnCommandHandler(_store, _store.Writer);

        Assert.True(await handler.Handle(new FinalizeVatReturnCommand(empty.Id), CancellationToken.None));
        Assert.False(await handler.Handle(new FinalizeVatReturnCommand(final.Id), CancellationToken.None));
        Assert.False(await handler.Handle(new FinalizeVatReturnCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        Assert.Empty(_store.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task BankReconciler_BooksEachSupplierPaymentByMovementNotByInvoice()
    {
        var invoice = AddInvoice(net: 100m, vat: 0m, deductibleVat: 0m);
        invoice.Status = "Posted";
        var bank = new BankAccount();
        _store.Typed<BankAccount>().Items.Add(bank);
        var first = Movement(bank.Id, -40m);
        var second = Movement(bank.Id, -60m);

        Assert.True(await _store.Reconciler.ApplyAsync(first, "PurchaseInvoice", invoice.Id));
        Assert.True(await _store.Reconciler.ApplyAsync(second, "PurchaseInvoice", invoice.Id));

        Assert.Equal(2, _store.Posting.Journals.Entries.Items.Count);
        Assert.All(_store.Posting.Journals.Entries.Items, e => Assert.Equal(JournalTypes.SupplierPaymentSource, e.SourceDocumentType));
        Assert.Equal(("Paid", 100m, "Matched"), (invoice.Status, invoice.PaidAmount, second.Status));
    }

    [Fact]
    public async Task BankReconciler_BooksACustomerReceiptOnTheLinkedBankAccount()
    {
        var ledgerBank = _store.Posting.Ledger.AddAccount("1021");
        var bank = new BankAccount { LedgerAccountId = ledgerBank.Id };
        _store.Typed<BankAccount>().Items.Add(bank);
        var invoice = new Invoice { InvoiceNumber = "INV-7", TotalGross = 80m };
        _store.Typed<Invoice>().Items.Add(invoice);
        var movement = Movement(bank.Id, 80m);

        Assert.True(await _store.Reconciler.ApplyAsync(movement, "Invoice", invoice.Id));

        var entry = Assert.Single(_store.Posting.Journals.Entries.Items);
        Assert.Equal((JournalTypes.CustomerPaymentSource, movement.Id, "paid"), (entry.SourceDocumentType, entry.SourceDocumentId, invoice.PaymentStatus));
        Assert.Equal(80m, _store.Posting.NetDebit(ledgerBank));
    }

    [Fact]
    public async Task BankReconciler_RefusesAReconciledMovementAndIgnoresUnknownDocuments()
    {
        var movement = Movement(Guid.NewGuid(), 10m);

        Assert.False(await _store.Reconciler.ApplyAsync(movement, "Invoice", Guid.NewGuid()));
        Assert.False(await _store.Reconciler.ApplyAsync(movement, "PurchaseInvoice", Guid.NewGuid()));
        movement.Status = "Matched";
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => _store.Reconciler.ApplyAsync(movement, "Invoice", Guid.NewGuid()));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _store.Reconciler.ApplyAsync(null!, "Invoice", Guid.NewGuid()));
        Assert.Empty(_store.Posting.Journals.Entries.Items);
    }

    [Fact]
    public async Task BankReconciler_AutoMatchesASupplierInvoiceByReference()
    {
        var invoice = AddInvoice(net: 50m, vat: 0m, deductibleVat: 0m);
        invoice.Status = "Posted";
        invoice.PaymentReference = "RF18 5390 0754 7034";
        var bank = new BankAccount();
        _store.Typed<BankAccount>().Items.Add(bank);
        var movement = Movement(bank.Id, -50m);
        movement.Reference = "RF18539007547034";

        Assert.True(await _store.Reconciler.TryAutoMatchAsync(movement));

        Assert.Equal((invoice.Id, JournalTypes.SupplierPaymentSource), (movement.MatchedDocumentId, Assert.Single(_store.Posting.Journals.Entries.Items).SourceDocumentType));
    }

    [Fact]
    public async Task Writer_ReusesAnExistingAccountAndRejectsNulls()
    {
        var first = await _store.Writer.AccountAsync(StandardAccount.Bank, role: null);
        var second = await _store.Writer.AccountAsync(StandardAccount.Bank, role: null);

        Assert.Equal(first, second);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _store.Writer.AccountAsync(null!, null));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _store.Writer.PostAsync(null!));
    }

    [Fact]
    public async Task Writer_RefusesAnUnbalancedEntryAndSkipsZeroLines()
    {
        var bank = await _store.Writer.AccountAsync(StandardAccount.Bank, role: null);
        var payables = await _store.Writer.AccountAsync(StandardAccount.Payables, role: null);

        var posted = await _store.Writer.PostAsync(new LedgerEntryRequest("manual_test", Guid.NewGuid(), Day, "Zero line", [new LedgerEntryLine(bank, 5m, 0m), new LedgerEntryLine(payables, 0m, 5m), new LedgerEntryLine(bank, 0m, 0m)]));

        Assert.Equal(2, posted.Lines.Count);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _store.Writer.PostAsync(new LedgerEntryRequest("manual_test", Guid.NewGuid(), Day, "Unbalanced", [new LedgerEntryLine(bank, 5m, 0m), new LedgerEntryLine(payables, 0m, 4m)])));
    }

    [Fact]
    public async Task Writer_OpensTheFiscalYearOfAPostingOutsideTheOpenYears()
    {
        var bank = await _store.Writer.AccountAsync(StandardAccount.Bank, role: null);
        var payables = await _store.Writer.AccountAsync(StandardAccount.Payables, role: null);
        var outside = new DateTime(2031, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

        var posted = await _store.Writer.PostAsync(new LedgerEntryRequest(JournalTypes.VatReturnSource, Guid.NewGuid(), outside, "Outside", [new LedgerEntryLine(bank, 5m, 0m), new LedgerEntryLine(payables, 0m, 5m)]));

        Assert.Equal(new DateOnly(2031, 1, 1), posted.Entry.PostingDate);
        Assert.Contains(_store.Posting.Ledger.FiscalYears.Items, y => string.Equals(y.YearCode, "FY2031", StringComparison.Ordinal));
        Assert.Equal(12, _store.Posting.Ledger.FiscalPeriods.Items.Count(p => p.StartDate.Year == 2031));
    }

    [Fact]
    public async Task Writer_RefusesAPostingInAClosedPeriod()
    {
        var bank = await _store.Writer.AccountAsync(StandardAccount.Bank, role: null);
        var payables = await _store.Writer.AccountAsync(StandardAccount.Payables, role: null);
        _ = _store.Posting.Ledger.AddCalendarYear(2024, closed: true);
        var closed = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _store.Writer.PostAsync(new LedgerEntryRequest(JournalTypes.VatReturnSource, Guid.NewGuid(), closed, "Closed", [new LedgerEntryLine(bank, 5m, 0m), new LedgerEntryLine(payables, 0m, 5m)])));
        Assert.Empty(_store.Posting.Journals.Entries.Items);
    }

    /// <inheritdoc/>
    public void Dispose() => _store.Dispose();

    private static BankTransaction Movement(Guid bankAccountId, decimal amount) =>
        new() { BankAccountId = bankAccountId, BookingDate = Day, Amount = amount, Currency = "EUR" };

    private PurchaseInvoice AddInvoice(decimal net, decimal vat, decimal deductibleVat)
    {
        PurchaseInvoice invoice = new() { DocumentNumber = "F-1", RegistrationDate = Day, Currency = "EUR", DeductibleVat = deductibleVat, TotalGross = net + vat };
        _store.Typed<PurchaseInvoice>().Items.Add(invoice);
        _store.Typed<PurchaseInvoiceLine>().Items.Add(new PurchaseInvoiceLine { PurchaseInvoiceId = invoice.Id, NetAmount = net, VatAmount = vat, DeductiblePercent = 100m });
        return invoice;
    }

    private FixedAsset AddAsset()
    {
        FixedAsset asset = new() { Code = "A-1", Description = "Press", AcquisitionDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified), AcquisitionCost = 1000m, RatePercent = 10m };
        _store.Typed<FixedAsset>().Items.Add(asset);
        return asset;
    }
}
