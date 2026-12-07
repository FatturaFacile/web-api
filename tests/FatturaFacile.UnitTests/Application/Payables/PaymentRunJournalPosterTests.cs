// <copyright file="PaymentRunJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Payables;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PaymentRunJournalPosterTests
{
    private static readonly DateOnly Execution = new(2026, 6, 30);

    private readonly PostingHarness _harness = new();

    [Fact]
    public async Task PostAsync_DebitsThePayablesAndCreditsTheBankAndTheCashDiscount()
    {
        var payables = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);
        var discount = _harness.AddRole(PostingAccountRoles.CashDiscountReceived, "4900", LedgerAccountTypes.Revenue);
        var bank = _harness.Ledger.AddAccount("1010");
        var run = Run(bank.Id);
        var supplier = Guid.NewGuid();

        var entryId = await Poster().PostAsync(run, [new SettledPayable(supplier, null, 98m, 2m), new SettledPayable(supplier, null, 50m, 0m)], CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.SupplierPaymentSource, run.Id, Execution, "PR-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.DocumentNumber));
        Assert.Equal((150m, -148m, -2m), (_harness.NetDebit(payables), _harness.NetDebit(bank), _harness.NetDebit(discount)));
        Assert.All(_harness.Journals.Lines.Items.Where(l => l.AccountId == payables.Id), l => Assert.Equal(supplier, l.PartnerId));
    }

    [Fact]
    public async Task PostAsync_SettlesTheOpenItemThatThePostingOfTheDocumentOpened()
    {
        var payables = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);
        var bank = _harness.Ledger.AddAccount("1010");
        var supplier = Guid.NewGuid();
        var invoice = await _harness.Poster.PostAsync(
            new SourcePosting(
                JournalTypes.VendorInvoiceSource,
                Guid.NewGuid(),
                new DateOnly(2026, 6, 1),
                "Supplier invoice",
                [
                    new JournalPostingLine { AccountId = _harness.Journals.Debit.Id, DebitAmount = 100m },
                    new JournalPostingLine { AccountId = payables.Id, CreditAmount = 100m, PartnerType = "supplier", PartnerId = supplier },
                ]),
            CancellationToken.None);

        _ = await Poster().PostAsync(Run(bank.Id), [new SettledPayable(supplier, invoice.Entry.Id, 100m, 0m)], CancellationToken.None);

        var item = _harness.Ledger.SupplierItems.Items.Single(i => i.JournalEntryId == invoice.Entry.Id);
        Assert.Equal((0m, SubledgerStatuses.Settled), (item.OpenAmount, item.Status));
    }

    [Fact]
    public async Task PostAsync_BooksARunOnlyOnce()
    {
        _ = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);
        var bank = _harness.Ledger.AddAccount("1010");
        var run = Run(bank.Id);
        IReadOnlyList<SettledPayable> settled = [new SettledPayable(Guid.NewGuid(), null, 40m, 0m)];

        var first = await Poster().PostAsync(run, settled, CancellationToken.None);
        var second = await Poster().PostAsync(run, settled, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_BooksNothingWhenNothingWasPaid()
    {
        var run = Run(Guid.NewGuid());

        var none = await Poster().PostAsync(run, [], CancellationToken.None);
        var offsetsOnly = await Poster().PostAsync(run, [new SettledPayable(Guid.NewGuid(), null, 0m, 0m)], CancellationToken.None);

        Assert.Null(none);
        Assert.Null(offsetsOnly);
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RefusesCashThatLeavesWithoutABankAccount()
    {
        _ = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(Run(null), [new SettledPayable(Guid.NewGuid(), null, 40m, 0m)], CancellationToken.None));

        Assert.Equal(PaymentRunJournalPoster.MissingBankAccountMessage, Assert.Single(error.Errors["bank_account_id"]));
    }

    [Fact]
    public async Task PostAsync_RefusesWithoutThePayablesRole() =>
        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(Run(Guid.NewGuid()), [new SettledPayable(Guid.NewGuid(), null, 40m, 0m)], CancellationToken.None));

    [Fact]
    public async Task PostAsync_RefusesACashDiscountWithoutTheDiscountRole()
    {
        _ = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);
        var bank = _harness.Ledger.AddAccount("1010");

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAsync(Run(bank.Id), [new SettledPayable(Guid.NewGuid(), null, 38m, 2m)], CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_BooksAPureCashDiscountWithoutABankAccount()
    {
        _ = _harness.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);
        var discount = _harness.AddRole(PostingAccountRoles.CashDiscountReceived, "4900", LedgerAccountTypes.Revenue);

        _ = await Poster().PostAsync(Run(null), [new SettledPayable(Guid.NewGuid(), null, 0m, 2m)], CancellationToken.None);

        Assert.Equal(-2m, _harness.NetDebit(discount));
    }

    [Fact]
    public async Task PostAsync_RejectsNullArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(Run(null), null!, CancellationToken.None));
    }

    private static PayablePaymentRun Run(Guid? bankAccountId)
    {
        var run = new PayablePaymentRun("PR-1", "EUR", Execution, Execution);
        run.Configure(includeSkonto: true, netCreditNotes: true, supplierIds: null, bankAccountId, notes: null);
        return run;
    }

    private PaymentRunJournalPoster Poster() => new(_harness.Poster, _harness.Journals.PostingAccounts);
}
