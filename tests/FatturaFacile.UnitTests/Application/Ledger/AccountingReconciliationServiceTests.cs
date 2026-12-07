// <copyright file="AccountingReconciliationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountingReconciliationServiceTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task RunAsync_ReceivablesBalanceWhenTheControlAccountEqualsTheOpenItems()
    {
        _harness.Receivable.SetReconciliation(isReconciliation: true, "customer");
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        var period = Period();

        var run = await _harness.Reconciliation.RunAsync(ReconciliationTypes.SubledgerAr, period.Id, CancellationToken.None);

        Assert.Equal((ReconciliationTypes.SubledgerAr, period.Id, _harness.Receivable.Id, ReconciliationTypes.Balanced), (run.ReconciliationType, run.PeriodId, run.AccountId, run.Status));
        Assert.Equal((900m, 900m, 0m), (run.GlBalance, run.SubledgerBalance, run.VarianceAmount));
        Assert.Equal("Reconciliation run for subledger_ar in " + period.PeriodName, run.Notes);
        Assert.Equal((_harness.Ledger.UserId, _harness.Ledger.Now), (run.ReconciledBy, run.ReconciledAt));
        Assert.Contains(run, _harness.Runs.Added);
        var item = Assert.Single(_harness.RunItems.Added);
        Assert.Equal((run.Id, "SUMMARY-SUBLEDGER_AR", 900m, 0m, true, ReconciliationTypes.Automatic), (item.ReconciliationRunId, item.ItemReference, item.ItemAmount, item.VarianceAmount, item.IsMatched, item.MatchType));
    }

    [Fact]
    public async Task RunAsync_ReceivablesIgnoreTheRevaluationEntries()
    {
        _harness.Receivable.SetReconciliation(isReconciliation: true, "customer");
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.25m, new DateOnly(2026, 12, 31));
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.Service.RevalueAsync(new DateOnly(2026, 12, 31), foreignCurrency: null, CancellationToken.None);

        var run = await _harness.Reconciliation.RunAsync(ReconciliationTypes.SubledgerAr, Period().Id, CancellationToken.None);

        Assert.Equal((ReconciliationTypes.Balanced, 900m), (run.Status, run.GlBalance));
    }

    [Fact]
    public async Task RunAsync_ReceivablesReportTheVarianceWhenTheItemsDiffer()
    {
        _harness.Receivable.SetReconciliation(isReconciliation: true, "customer");
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _harness.Ledger.CustomerItems.Items[0].Settle(400m, SubledgerStatuses.Partial);

        var run = await _harness.Reconciliation.RunAsync(ReconciliationTypes.SubledgerAr, Period().Id, CancellationToken.None);

        Assert.Equal((ReconciliationTypes.Discrepancy, 900m, 360m, 540m), (run.Status, run.GlBalance, run.SubledgerBalance, run.VarianceAmount));
        Assert.False(Assert.Single(_harness.RunItems.Added).IsMatched);
    }

    [Fact]
    public async Task RunAsync_ReceivablesFallBackToTheAccount1100()
    {
        _ = await _harness.Journals.PostAsync(March, 100m);

        var run = await _harness.Reconciliation.RunAsync(ReconciliationTypes.SubledgerAr, Period().Id, CancellationToken.None);

        Assert.Equal((_harness.Journals.Debit.Id, 100m, 0m), (run.AccountId, run.GlBalance, run.SubledgerBalance));
    }

    [Fact]
    public async Task RunAsync_PayablesAreTheCreditBalanceOfTheAccount2000()
    {
        _ = await _harness.PostPayableAsync(200m, 0.5m);

        var run = await _harness.Reconciliation.RunAsync(ReconciliationTypes.SubledgerAp, Period().Id, CancellationToken.None);

        Assert.Equal((_harness.Payable.Id, ReconciliationTypes.Balanced, 100m, 100m), (run.AccountId, run.Status, run.GlBalance, run.SubledgerBalance));
        Assert.Equal("SUMMARY-SUBLEDGER_AP", Assert.Single(_harness.RunItems.Added).ItemReference);
    }

    [Fact]
    public async Task RunAsync_PayablesUseTheSupplierControlAccountWhenOneIsFlagged()
    {
        var flagged = _harness.Ledger.AddAccount("2100", type: LedgerAccountTypes.Liability);
        flagged.SetReconciliation(isReconciliation: true, "supplier");

        var run = await _harness.Reconciliation.RunAsync(ReconciliationTypes.SubledgerAp, Period().Id, CancellationToken.None);

        Assert.Equal(flagged.Id, run.AccountId);
    }

    [Fact]
    public async Task RunAsync_TheGoodsReceiptClearingAccountIsCreatedWhenMissingAndThenReused()
    {
        var first = await _harness.Reconciliation.RunAsync(ReconciliationTypes.GrIr, Period().Id, CancellationToken.None);
        var second = await _harness.Reconciliation.RunAsync(ReconciliationTypes.GrIr, Period().Id, CancellationToken.None);

        var created = Assert.Single(_harness.Ledger.Accounts.Added);
        Assert.Equal(("2010", "GR/IR Clearing Account", LedgerAccountTypes.Liability, "gr_ir"), (created.AccountCode, created.Name, created.AccountType, created.ReconciliationType));
        Assert.Equal((created.Id, created.Id), (first.AccountId, second.AccountId));
        Assert.Equal((ReconciliationTypes.Balanced, 0m, 0m), (first.Status, first.GlBalance, first.SubledgerBalance));
        Assert.Equal("GR/IR clearing reconciliation in " + Period().PeriodName, first.Notes);
        Assert.Equal("GRIR-NET-CLEARING", _harness.RunItems.Added[0].ItemReference);
    }

    [Fact]
    public async Task RunAsync_TheGoodsReceiptClearingBalanceIsTheCreditBalance()
    {
        var clearing = _harness.Ledger.AddAccount("2010", type: LedgerAccountTypes.Liability);
        var request = _harness.Journals.Request(March, 50m) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Journals.Debit.Id, DebitAmount = 50m },
                new JournalPostingLine { AccountId = clearing.Id, CreditAmount = 50m },
            ],
        };
        _ = await _harness.Journals.Posting.CreateAndPostAsync(request, _harness.Ledger.UserId, CancellationToken.None);

        var run = await _harness.Reconciliation.RunAsync(ReconciliationTypes.GrIr, Period().Id, CancellationToken.None);

        Assert.Equal((clearing.Id, ReconciliationTypes.Discrepancy, 50m, 50m), (run.AccountId, run.Status, run.GlBalance, run.VarianceAmount));
        Assert.Empty(_harness.Ledger.Accounts.Added);
    }

    [Fact]
    public async Task RunAsync_OtherTypesUseTheFlaggedAccountOrTheFirstOne()
    {
        var inventory = _harness.Ledger.AddAccount("1400");
        inventory.SetReconciliation(isReconciliation: true, ReconciliationTypes.Inventory);
        var request = _harness.Journals.Request(March, 70m) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = inventory.Id, DebitAmount = 70m },
                new JournalPostingLine { AccountId = _harness.Journals.Credit.Id, CreditAmount = 70m },
            ],
        };
        _ = await _harness.Journals.Posting.CreateAndPostAsync(request, _harness.Ledger.UserId, CancellationToken.None);

        var flagged = await _harness.Reconciliation.RunAsync(ReconciliationTypes.Inventory, Period().Id, CancellationToken.None);
        var first = await _harness.Reconciliation.RunAsync(ReconciliationTypes.Project, Period().Id, CancellationToken.None);

        Assert.Equal((inventory.Id, ReconciliationTypes.Discrepancy, 70m), (flagged.AccountId, flagged.Status, flagged.VarianceAmount));
        Assert.Equal((_harness.Journals.Debit.Id, ReconciliationTypes.Balanced), (first.AccountId, first.Status));
        Assert.Equal("SUMMARY-PROJECT", _harness.RunItems.Added[1].ItemReference);
    }

    [Fact]
    public async Task RunAsync_WithoutAnActiveAccountOnlyTheClearingTypeCanBeRun()
    {
        foreach (var account in _harness.Ledger.Accounts.Items)
        {
            account.SetActive(active: false);
        }

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciliation.RunAsync(ReconciliationTypes.Inventory, Period().Id, CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Reconciliation.RunAsync(ReconciliationTypes.SubledgerAr, Period().Id, CancellationToken.None));
        var clearing = await _harness.Reconciliation.RunAsync(ReconciliationTypes.GrIr, Period().Id, CancellationToken.None);

        Assert.Contains("inventory", missing.Message, StringComparison.Ordinal);
        Assert.Equal(ReconciliationTypes.Balanced, clearing.Status);
    }

    [Fact]
    public async Task RunAsync_RejectsAnUnknownPeriodAndANullType()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Reconciliation.RunAsync(ReconciliationTypes.Inventory, Guid.NewGuid(), CancellationToken.None));

        Assert.Contains(ReconciliationErrors.PeriodField, error.Errors.Keys);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reconciliation.RunAsync(null!, Period().Id, CancellationToken.None));
    }

    private FiscalPeriod Period() => _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 3);
}
