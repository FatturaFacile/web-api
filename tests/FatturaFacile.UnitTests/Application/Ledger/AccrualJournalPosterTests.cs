// <copyright file="AccrualJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualJournalPosterTests
{
    private static readonly DateOnly Cutoff = new(2026, 12, 31);

    private readonly AccrualHarness _harness = new();

    [Theory]
    [InlineData(AccrualTypes.AccruedRevenue, false)]
    [InlineData(AccrualTypes.AccruedExpense, true)]
    [InlineData(AccrualTypes.PrepaidExpense, false)]
    [InlineData(AccrualTypes.DeferredRevenue, true)]
    public async Task PostAsync_DebitsTheSideTheTypeSays(string type, bool debitsIncome)
    {
        var accrual = NewAccrual(type);

        var posted = await _harness.Poster.PostAsync(accrual, CancellationToken.None);

        var debit = Assert.Single(posted.Lines, l => l.DebitAmount > 0m);
        var credit = Assert.Single(posted.Lines, l => l.CreditAmount > 0m);
        Assert.Equal(debitsIncome ? accrual.IncomeStatementAccountId : accrual.BalanceSheetAccountId, debit.AccountId);
        Assert.Equal(debitsIncome ? accrual.BalanceSheetAccountId : accrual.IncomeStatementAccountId, credit.AccountId);
        Assert.Equal((600m, 600m), (debit.DebitAmount, credit.CreditAmount));
    }

    [Fact]
    public async Task PostAsync_PostsAnAdjustingEntryOnTheCutoffThatReversesTheDayAfter()
    {
        var accrual = NewAccrual(AccrualTypes.AccruedExpense);
        accrual.LinkSource(AccrualSourceTypes.PassiveInvoiceLine, "passive_invoice", Guid.NewGuid(), Guid.NewGuid(), "FT-9");

        var posted = await _harness.Poster.PostAsync(accrual, CancellationToken.None);

        Assert.Equal(JournalTypes.Adjusting, posted.Entry.JournalType);
        Assert.Equal((JournalTypes.AccrualSource, accrual.Id), (posted.Entry.SourceDocumentType, posted.Entry.SourceDocumentId));
        Assert.Equal((Cutoff, Cutoff, new DateOnly(2027, 1, 1)), (posted.Entry.PostingDate, posted.Entry.DocumentDate, posted.Entry.AutoReverseOn));
        Assert.Equal("FT-9", posted.Entry.DocumentNumber);
        Assert.Equal("Insurance (accrued_expense at 2026-12-31)", posted.Entry.Description);
        Assert.Equal(JournalStatuses.Posted, posted.Entry.Status);
    }

    [Fact]
    public async Task PostAsync_CarriesTheCostCenterOnTheIncomeStatementLineOnly()
    {
        var costCenter = Guid.NewGuid();
        var accrual = NewAccrual(AccrualTypes.PrepaidExpense, costCenter: costCenter);

        var posted = await _harness.Poster.PostAsync(accrual, CancellationToken.None);

        Assert.Equal(costCenter, posted.Lines.Single(l => l.AccountId == accrual.IncomeStatementAccountId).CostCenterId);
        Assert.Null(posted.Lines.Single(l => l.AccountId == accrual.BalanceSheetAccountId).CostCenterId);
    }

    [Fact]
    public async Task PostAsync_KeepsAMaximumLengthDescriptionWithinTheLimits()
    {
        var accrual = NewAccrual(AccrualTypes.AccruedExpense, description: new string('x', Accrual.DescriptionMaxLength));

        var posted = await _harness.Poster.PostAsync(accrual, CancellationToken.None);

        Assert.True(posted.Entry.Description.Length <= JournalTypes.DescriptionMaxLength);
        Assert.All(posted.Lines, l => Assert.True(l.Description.Length <= JournalTypes.LineDescriptionMaxLength));
        Assert.Equal(new string('x', Accrual.DescriptionMaxLength), posted.Lines[0].Description);
    }

    [Fact]
    public async Task PostAsync_RefusesACutoffWithoutAFiscalPeriod()
    {
        var accrual = NewAccrual(AccrualTypes.AccruedExpense, cutoff: new DateOnly(2035, 12, 31));

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Poster.PostAsync(accrual, CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RejectsANullAccrual() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Poster.PostAsync(null!, CancellationToken.None));

    private Accrual NewAccrual(string type, string description = "Insurance", Guid? costCenter = null, DateOnly? cutoff = null)
    {
        var draft = _harness.Draft(type);
        var day = cutoff ?? Cutoff;
        var accrual = new Accrual(type, description, 1200m, draft.CoverageStart, draft.CoverageEnd, day, 120, 61, 600m, draft.IncomeStatementAccountId, draft.BalanceSheetAccountId, day.AddDays(1));
        accrual.Describe(fiscalYearId: null, "EUR", costCenter, periodDays: 61, recognizedAmount: 600m);
        return accrual;
    }
}
