// <copyright file="AccrualDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An accrual or deferral as the API returns it (Laravel "AccrualResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="FiscalYearId">The fiscal year of the cut-off, when known.</param>
/// <param name="AccrualType">The type.</param>
/// <param name="SourceType">Where the accrual comes from.</param>
/// <param name="SourceDocumentType">The type of the source document.</param>
/// <param name="SourceDocumentId">The source document.</param>
/// <param name="SourceLineId">The line of the source document.</param>
/// <param name="SourceDocumentNumber">The number of the source document.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="Description">The description.</param>
/// <param name="TotalAmount">The total amount with four decimals.</param>
/// <param name="CoverageStart">The first day of the coverage.</param>
/// <param name="CoverageEnd">The last day of the coverage.</param>
/// <param name="CutoffDate">The cut-off date.</param>
/// <param name="CoverageDays">The days of the coverage.</param>
/// <param name="AccruedDays">The days of the accrued or deferred share.</param>
/// <param name="PeriodDays">The days of the coverage inside the fiscal year of the cut-off.</param>
/// <param name="RecognizedAmount">The amount recognised in the fiscal year of the cut-off, with four decimals.</param>
/// <param name="Amount">The amount of the share with four decimals.</param>
/// <param name="IncomeStatementAccountId">The income statement account.</param>
/// <param name="BalanceSheetAccountId">The balance sheet account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="JournalEntryId">The entry of the accrual.</param>
/// <param name="JournalStatus">The status of the entry: posted, pending_approval or reversed.</param>
/// <param name="ReversalDate">The date the entry is reversed on.</param>
/// <param name="ReversalJournalEntryId">The reversal entry, once posted.</param>
/// <param name="CreatedBy">The user who created the accrual.</param>
/// <param name="CreatedAt">The instant the accrual was created.</param>
public sealed record AccrualDto(
    Guid Id,
    Guid? FiscalYearId,
    string AccrualType,
    string SourceType,
    string? SourceDocumentType,
    Guid? SourceDocumentId,
    Guid? SourceLineId,
    string? SourceDocumentNumber,
    string? Currency,
    string Description,
    string TotalAmount,
    string CoverageStart,
    string CoverageEnd,
    string CutoffDate,
    int CoverageDays,
    int AccruedDays,
    int? PeriodDays,
    string? RecognizedAmount,
    string Amount,
    Guid IncomeStatementAccountId,
    Guid BalanceSheetAccountId,
    Guid? CostCenterId,
    Guid? JournalEntryId,
    string? JournalStatus,
    string ReversalDate,
    Guid? ReversalJournalEntryId,
    Guid? CreatedBy,
    string? CreatedAt)
{
    /// <summary>
    /// Builds the DTO of an accrual. The reversal entry is the one stored on the accrual or, when the entry of the accrual was
    /// reversed, the reversal that entry points to.
    /// </summary>
    /// <param name="accrual">The accrual.</param>
    /// <param name="entry">The entry of the accrual, if loaded.</param>
    /// <returns>The DTO.</returns>
    public static AccrualDto From(Accrual accrual, JournalEntry? entry)
    {
        ArgumentNullException.ThrowIfNull(accrual);
        var reversalId = accrual.ReversalJournalEntryId;
        if (reversalId is null && entry is not null && string.Equals(entry.Status, JournalStatuses.Reversed, StringComparison.Ordinal))
        {
            reversalId = entry.ReversalJournalEntryId;
        }

        return new AccrualDto(
            accrual.Id,
            accrual.FiscalYearId,
            accrual.AccrualType,
            accrual.SourceType,
            accrual.SourceDocumentType,
            accrual.SourceDocumentId,
            accrual.SourceLineId,
            accrual.SourceDocumentNumber,
            accrual.Currency,
            accrual.Description,
            AccrualAmounts.Text4(accrual.TotalAmount),
            LedgerDateFormat.Day(accrual.CoverageStart),
            LedgerDateFormat.Day(accrual.CoverageEnd),
            LedgerDateFormat.Day(accrual.CutoffDate),
            accrual.CoverageDays,
            accrual.AccruedDays,
            accrual.PeriodDays,
            accrual.RecognizedAmount is { } recognized ? AccrualAmounts.Text4(recognized) : null,
            AccrualAmounts.Text4(accrual.Amount),
            accrual.IncomeStatementAccountId,
            accrual.BalanceSheetAccountId,
            accrual.CostCenterId,
            accrual.JournalEntryId,
            entry?.Status,
            LedgerDateFormat.Day(accrual.ReversalDate),
            reversalId,
            accrual.CreatedBy,
            LedgerDateFormat.Instant(accrual.CreatedAt));
    }
}
