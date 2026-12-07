// <copyright file="AccrualServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualServiceTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task CreateAsync_ADeferralKeepsTheShareAfterTheCutoffAndRecognisesTheRest()
    {
        var costCenter = Guid.NewGuid();

        var created = await _harness.Service.CreateAsync(_harness.Draft() with { CostCenterId = costCenter }, CancellationToken.None);

        var accrual = created.Accrual;
        Assert.Equal((120, 59, 61), (accrual.CoverageDays, accrual.AccruedDays, accrual.PeriodDays));
        Assert.Equal((590m, 610m, 1200m), (accrual.Amount, accrual.RecognizedAmount, accrual.TotalAmount));
        Assert.Equal((new DateOnly(2026, 12, 31), new DateOnly(2027, 1, 1)), (accrual.CutoffDate, accrual.ReversalDate));
        Assert.Equal(costCenter, accrual.CostCenterId);
        Assert.Equal(await _harness.Journals.Currency.CodeAsync(CancellationToken.None), accrual.Currency);
        Assert.Equal(created.Entry.Id, accrual.JournalEntryId);
        Assert.Contains(accrual, _harness.Journals.Accruals.Added);
        Assert.Equal(AccrualSourceTypes.Manual, accrual.SourceType);
    }

    [Fact]
    public async Task CreateAsync_AnAccrualKeepsTheShareUpToTheCutoff()
    {
        var created = await _harness.Service.CreateAsync(_harness.Draft(AccrualTypes.AccruedExpense), CancellationToken.None);

        Assert.Equal((120, 61, 61), (created.Accrual.CoverageDays, created.Accrual.AccruedDays, created.Accrual.PeriodDays));
        Assert.Equal((610m, 610m), (created.Accrual.Amount, created.Accrual.RecognizedAmount));
        Assert.Equal(JournalTypes.Adjusting, created.Entry.JournalType);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task CreateAsync_RefusesACutoffBeforeTheCoverageOrOnItsLastDay(int offset)
    {
        var draft = _harness.Draft();
        draft = draft with { CutoffDate = offset < 0 ? draft.CoverageStart.AddDays(-1) : draft.CoverageEnd };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.CreateAsync(draft, CancellationToken.None));

        Assert.Contains("cutoff_date", error.Errors.Keys);
    }

    [Fact]
    public async Task CreateAsync_RefusesAccountsOfTheWrongTypeOnBothSides()
    {
        var draft = _harness.Draft() with { IncomeStatementAccountId = _harness.Journals.Debit.Id, BalanceSheetAccountId = _harness.Deferred.Id };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.CreateAsync(draft, CancellationToken.None));

        Assert.Equal(new[] { "balance_sheet_account_id", "income_statement_account_id" }, error.Errors.Keys.Order(StringComparer.Ordinal).ToArray());
        Assert.Contains("expense / cogs", error.Errors["income_statement_account_id"][0], StringComparison.Ordinal);
        Assert.Contains("asset", error.Errors["balance_sheet_account_id"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task CreateAsync_RefusesAnUnknownAccountOnOneSideOnly()
    {
        var draft = _harness.Draft() with { BalanceSheetAccountId = Guid.NewGuid() };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.CreateAsync(draft, CancellationToken.None));

        Assert.Equal("balance_sheet_account_id", Assert.Single(error.Errors).Key);
        Assert.Empty(_harness.Journals.Accruals.Added);
    }

    [Fact]
    public async Task CreateAsync_RefusesAShareThatRoundsToNothing()
    {
        var draft = _harness.Draft() with { TotalAmount = 0.01m };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.CreateAsync(draft, CancellationToken.None));

        Assert.Equal(AccrualErrors.NothingToPostMessage, error.Errors["total_amount"][0]);
    }

    [Fact]
    public async Task CreateAsync_RejectsANullDraft() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service.CreateAsync(null!, CancellationToken.None));
}
