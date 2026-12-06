// <copyright file="JournalSupportServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class JournalSupportServicesTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();

    private FiscalPeriod March2026 => _harness.Ledger.FiscalPeriods.Items.Single(p => p.PeriodNumber == 3);

    [Fact]
    public async Task PeriodLockChecker_AnOpenPeriodWithoutLocksIsNotLocked() =>
        Assert.False(await _harness.Locks.IsLockedAsync(March2026, "gl", CancellationToken.None));

    [Fact]
    public async Task PeriodLockChecker_AClosedPeriodIsLocked()
    {
        March2026.Close();

        Assert.True(await _harness.Locks.IsLockedAsync(March2026, PeriodLockChecker.GeneralLedger, CancellationToken.None));
    }

    [Fact]
    public async Task PeriodLockChecker_AFiduciaryLockedPeriodIsLocked()
    {
        March2026.LockByFiduciary(_harness.Ledger.Now, "fiduciary", reason: null);

        Assert.True(await _harness.Locks.IsLockedAsync(March2026, PeriodLockChecker.GeneralLedger, CancellationToken.None));
    }

    [Fact]
    public async Task PeriodLockChecker_ALockOfTheSubledgerLocksOnlyThatSubledger()
    {
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(March2026.Id, "AP", Guid.NewGuid(), _harness.Ledger.Now));

        Assert.True(await _harness.Locks.IsLockedAsync(March2026, "ap", CancellationToken.None));
        Assert.False(await _harness.Locks.IsLockedAsync(March2026, PeriodLockChecker.GeneralLedger, CancellationToken.None));
    }

    [Fact]
    public async Task PeriodLockChecker_AnUnlockedLockDoesNotLock()
    {
        var periodLock = new PeriodLock(March2026.Id, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now);
        periodLock.Unlock();
        _harness.Ledger.PeriodLocks.Items.Add(periodLock);

        Assert.False(await _harness.Locks.IsLockedAsync(March2026, PeriodLockChecker.GeneralLedger, CancellationToken.None));
    }

    [Fact]
    public async Task PeriodLockChecker_RejectsABlankSubledgerAndANullPeriod()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Locks.IsLockedAsync(null!, "GL", CancellationToken.None));
        await Assert.ThrowsAnyAsync<ArgumentException>(() => _harness.Locks.IsLockedAsync(March2026, " ", CancellationToken.None));
    }

    [Fact]
    public async Task FiscalPeriodResolver_FindsTheOpenPeriodOfTheDate()
    {
        var period = await _harness.Periods.ForDateAsync(March, CancellationToken.None);

        Assert.Equal(March2026.Id, period.Id);
    }

    [Fact]
    public async Task FiscalPeriodResolver_PrefersTheAdjustmentPeriodWhenTheRegularOneIsClosed()
    {
        var december = _harness.Ledger.FiscalPeriods.Items.Single(p => p.PeriodNumber == 12);
        var adjustment = _harness.Ledger.AddPeriod(_harness.Year, 13);
        december.Close();

        var period = await _harness.Periods.ForDateAsync(new DateOnly(2026, 12, 31), CancellationToken.None);

        Assert.Equal(adjustment.Id, period.Id);
    }

    [Fact]
    public async Task FiscalPeriodResolver_RefusesADateWithoutPeriodAndADateInAClosedPeriod()
    {
        var missing = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Periods.ForDateAsync(new DateOnly(2035, 1, 1), CancellationToken.None));
        Assert.Contains(JournalErrors.PeriodField, missing.Errors.Keys);
        March2026.Close();

        var closed = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Periods.ForDateAsync(March, CancellationToken.None));

        Assert.Contains(JournalErrors.PeriodField, closed.Errors.Keys);
    }

    [Fact]
    public async Task JournalNumberAssigner_NumbersEachYearApartAndKeepsAnAssignedNumber()
    {
        var period = March2026;
        var first = Entry(period);
        var second = Entry(period);
        var numbered = Entry(period);
        numbered.AssignNumber(period.FiscalYearId, 40);

        await _harness.Numbers.AssignAsync(first, period, CancellationToken.None);
        await _harness.Numbers.AssignAsync(second, period, CancellationToken.None);
        await _harness.Numbers.AssignAsync(numbered, period, CancellationToken.None);

        Assert.Equal((1, 2, 40), (first.JournalNumber, second.JournalNumber, numbered.JournalNumber));
        Assert.Single(_harness.Sequences.Items);
    }

    [Fact]
    public async Task JournalNumberAssigner_ContinuesAnExistingSequenceAndRejectsNulls()
    {
        var sequence = new JournalNumberSequence(_harness.Year.Id);
        _ = sequence.Next();
        _ = sequence.Next();
        _harness.Sequences.Items.Add(sequence);
        var entry = Entry(March2026);

        await _harness.Numbers.AssignAsync(entry, March2026, CancellationToken.None);

        Assert.Equal(3, entry.JournalNumber);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Numbers.AssignAsync(null!, March2026, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Numbers.AssignAsync(entry, null!, CancellationToken.None));
    }

    [Fact]
    public async Task AccountingCurrency_IsTheDefaultCurrencyOfTheTenantOrEuro()
    {
        Assert.Equal("EUR", await _harness.Currency.CodeAsync(CancellationToken.None));
        _harness.Ledger.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);

        Assert.Equal(AccountingCurrency.Fallback, await _harness.Currency.CodeAsync(CancellationToken.None));
    }

    [Fact]
    public async Task AccountingCurrency_ResolvesTheRateOfTheDate()
    {
        var rate = new ExchangeRate("USD", "EUR", new DateOnly(2026, 3, 1), 0.9m);
        rate.AssignTenant(_harness.Ledger.Tenant.Id);
        _harness.ExchangeRates.Items.Add(rate);

        Assert.Equal(1m, await _harness.Currency.RateOnAsync("EUR", March, CancellationToken.None));
        Assert.Equal(0.9m, await _harness.Currency.RateOnAsync("usd", March, CancellationToken.None));
    }

    [Fact]
    public async Task LedgerPostingAccounts_ReturnsTheDefaultAccountOfTheRoleOrRefuses()
    {
        var rounding = _harness.Ledger.AddAccount("6900", type: LedgerAccountTypes.Expense);
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.Rounding, rounding.Id));

        var found = await _harness.PostingAccounts.RequireAsync(PostingAccountRoles.Rounding, CancellationToken.None);

        Assert.Equal(rounding.Id, found.Id);
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.PostingAccounts.RequireAsync(PostingAccountRoles.RetainedEarnings, CancellationToken.None));
        Assert.Contains(JournalErrors.LedgerField, error.Errors.Keys);
    }

    [Fact]
    public async Task JournalPostingService_RoundsAConversionResidualOntoTheRoundingAccount()
    {
        var rounding = _harness.Ledger.AddAccount("6900", type: LedgerAccountTypes.Expense);
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.Rounding, rounding.Id));
        var request = _harness.Request(March) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 100m, Currency = "USD", ExchangeRate = 0.9m },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 90.01m },
            ],
        };

        var posted = await _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        Assert.Equal(3, posted.Lines.Count);
        var line = posted.Lines[2];
        Assert.Equal((rounding.Id, 0.01m, 0m), (line.AccountId, line.DebitAmount, line.CreditAmount));
        Assert.Equal(posted.Lines.Sum(l => l.LedgerDebit()), posted.Lines.Sum(l => l.LedgerCredit()));
    }

    [Fact]
    public void JournalAmounts_RoundHalfAwayFromZero()
    {
        Assert.Equal(1.2346m, JournalAmounts.Ledger(1.23455m));
        Assert.Equal(0.123457m, JournalAmounts.Rate(0.1234565m));
        Assert.Equal("12.5000", JournalAmounts.Text(12.5m));
    }

    [Fact]
    public void SubledgerOpenItems_StartEmpty()
    {
        var opened = new SubledgerOpenItems();

        Assert.Empty(opened.Customers);
        Assert.Empty(opened.Suppliers);
    }

    [Fact]
    public void JournalErrors_BuildTheirCodesAndParameters()
    {
        var missing = JournalErrors.JournalMissing();
        var status = JournalErrors.NotDraftForSubmit("posted");
        var due = JournalErrors.RecurringIsNotDue("Rent", March);
        var inactive = JournalErrors.RecurringIsNotActive("Rent", "paused");

        Assert.IsType<EntityNotFoundException>(missing);
        Assert.Equal((JournalErrors.JournalNotFound, JournalErrors.RecurringNotFound), (missing.Code, JournalErrors.RecurringMissing().Code));
        Assert.Equal("posted", status.Parameters?["status"]);
        Assert.Equal("2026-03-31", due.Parameters?["date"]);
        Assert.Equal(("Rent", "paused"), (inactive.Parameters?["name"], inactive.Parameters?["status"]));
        Assert.Equal(JournalErrors.ApproveOnlyPending, JournalErrors.NotPendingForApprove("draft").Code);
        Assert.Equal(JournalErrors.RejectOnlyPending, JournalErrors.NotPendingForReject("draft").Code);
        Assert.Equal(JournalErrors.PostStatus, JournalErrors.CannotPost("reversed").Code);
        Assert.Equal(JournalErrors.FourEyes, JournalErrors.SamePerson().Code);
        Assert.Equal(JournalErrors.NeedsSecondApproval, JournalErrors.NeedsApproval().Code);
        Assert.Equal(JournalErrors.RecurringEnded, JournalErrors.RecurringHasEnded().Code);
        Assert.Equal(JournalErrors.ReverseStatus, JournalErrors.OnlyPostedReversible().Code);
        Assert.Equal(JournalErrors.VatSettlementLocked, JournalErrors.VatSettlementNotReversible().Code);
    }

    [Fact]
    public void JournalErrors_ValidationErrorsAreKeyedByTheirField()
    {
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.Unbalanced().Errors.Keys);
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.UnbalancedDraft().Errors.Keys);
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.PeriodLocked("March").Errors.Keys);
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.DraftPeriodLocked("March").Errors.Keys);
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.TargetPeriodLocked("March").Errors.Keys);
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.ConversionResidual("EUR", 0.5m).Errors.Keys);
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.ForeignAccount(Guid.NewGuid()).Errors.Keys);
        Assert.Contains(JournalErrors.LedgerField, JournalErrors.MissingPostingAccount("rounding").Errors.Keys);
        Assert.Contains(JournalErrors.PeriodField, JournalErrors.NoPeriodForDate(March).Errors.Keys);
        Assert.Contains(JournalErrors.PeriodField, JournalErrors.PeriodClosed("March", March).Errors.Keys);
        Assert.Contains(JournalErrors.PeriodField, JournalErrors.DateOutsidePeriod(March, "April").Errors.Keys);
    }

    private static JournalEntry Entry(FiscalPeriod period) =>
        new(period.Id, "JE-" + Guid.NewGuid().ToString("N")[..6], March, March, "Sale", JournalTypes.StatutoryLedger, JournalTypes.Standard);
}
