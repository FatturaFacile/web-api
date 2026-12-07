// <copyright file="AccrualDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualDtoTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public void From_RejectsANullAccrual() =>
        Assert.Throws<ArgumentNullException>(() => AccrualDto.From(null!, entry: null));

    [Fact]
    public void From_WritesTheFiguresWithFourDecimalsAndTheDatesAsDays()
    {
        var accrual = NewAccrual();
        var sourceDocument = Guid.NewGuid();
        var sourceLine = Guid.NewGuid();
        var costCenter = Guid.NewGuid();
        var fiscalYear = Guid.NewGuid();
        accrual.LinkSource(AccrualSourceTypes.SalesInvoiceLine, "sales_invoice", sourceDocument, sourceLine, "FA-1");
        accrual.Describe(fiscalYear, "eur", costCenter, periodDays: 61, recognizedAmount: 610m);
        accrual.LinkJournal(Guid.NewGuid());

        var dto = AccrualDto.From(accrual, entry: null);

        Assert.Equal((accrual.Id, fiscalYear, AccrualTypes.PrepaidExpense, AccrualSourceTypes.SalesInvoiceLine), (dto.Id, dto.FiscalYearId, dto.AccrualType, dto.SourceType));
        Assert.Equal(("sales_invoice", sourceDocument, sourceLine, "FA-1", "EUR"), (dto.SourceDocumentType, dto.SourceDocumentId, dto.SourceLineId, dto.SourceDocumentNumber, dto.Currency));
        Assert.Equal(("Insurance", "1200.0000", "590.0000", "610.0000"), (dto.Description, dto.TotalAmount, dto.Amount, dto.RecognizedAmount));
        Assert.Equal(("2026-11-01", "2027-02-28", "2026-12-31", "2027-01-01"), (dto.CoverageStart, dto.CoverageEnd, dto.CutoffDate, dto.ReversalDate));
        Assert.Equal((120, 59, 61), (dto.CoverageDays, dto.AccruedDays, dto.PeriodDays));
        Assert.Equal((accrual.IncomeStatementAccountId, accrual.BalanceSheetAccountId, costCenter, accrual.JournalEntryId), (dto.IncomeStatementAccountId, dto.BalanceSheetAccountId, dto.CostCenterId, dto.JournalEntryId));
        Assert.Equal(LedgerDateFormat.Instant(accrual.CreatedAt), dto.CreatedAt);
        Assert.Null(dto.JournalStatus);
        Assert.Null(dto.ReversalJournalEntryId);
    }

    [Fact]
    public void From_AnAccrualWithoutCompetenceFiguresHasNoRecognisedAmount()
    {
        var dto = AccrualDto.From(NewAccrual(), entry: null);

        Assert.Null(dto.RecognizedAmount);
        Assert.Null(dto.PeriodDays);
        Assert.Null(dto.Currency);
    }

    [Fact]
    public async Task From_TheStatusOfThePostedEntryIsReportedWithoutAReversal()
    {
        var created = await _harness.Service.CreateAsync(_harness.Draft(), CancellationToken.None);

        var dto = AccrualDto.From(created.Accrual, created.Entry);

        Assert.Equal(JournalStatuses.Posted, dto.JournalStatus);
        Assert.Null(dto.ReversalJournalEntryId);
    }

    [Fact]
    public void From_TheReversalStoredOnTheAccrualWins()
    {
        var accrual = NewAccrual();
        var reversal = Guid.NewGuid();
        accrual.MarkReversed(reversal);

        var dto = AccrualDto.From(accrual, entry: null);

        Assert.Equal(reversal, dto.ReversalJournalEntryId);
    }

    [Fact]
    public async Task From_AReversedEntryPointsToItsReversal()
    {
        var created = await _harness.Service.CreateAsync(_harness.Draft() with { CutoffDate = new DateOnly(2026, 11, 30) }, CancellationToken.None);
        var reversal = await _harness.Journals.Posting.ReverseAsync(created.Entry.Id, new DateOnly(2026, 12, 1), "Test", actor: null, CancellationToken.None);

        var dto = AccrualDto.From(created.Accrual, created.Entry);

        Assert.Equal((JournalStatuses.Reversed, reversal.Entry.Id), (dto.JournalStatus, dto.ReversalJournalEntryId));
    }

    private Accrual NewAccrual()
    {
        var draft = _harness.Draft();
        return new Accrual(draft.AccrualType, draft.Description, 1200m, draft.CoverageStart, draft.CoverageEnd, draft.CutoffDate, 120, 59, 590m, draft.IncomeStatementAccountId, draft.BalanceSheetAccountId, draft.CutoffDate.AddDays(1));
    }
}
