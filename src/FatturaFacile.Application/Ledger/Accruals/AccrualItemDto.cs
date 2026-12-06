// <copyright file="AccrualItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// One item of the year-end accruals and deferrals schedule: a line with competence dates, or a stored accrual, with the amounts of
/// its transitory share and the entries that closed and reversed it (Laravel "AccrualScheduleService::formatRow").
/// </summary>
/// <param name="ItemKey">The key of the item: its source type and line, as "journal_line:uuid".</param>
/// <param name="AccrualId">The stored accrual of the item, once its closing entry is posted.</param>
/// <param name="AccrualType">The type.</param>
/// <param name="SourceType">Where the item comes from.</param>
/// <param name="SourceDocumentType">The type of the source document.</param>
/// <param name="SourceDocumentId">The source document.</param>
/// <param name="SourceLineId">The line of the source document, or the accrual of a manual item.</param>
/// <param name="SourceDocumentNumber">The number of the source document.</param>
/// <param name="DocumentDate">The date of the source document.</param>
/// <param name="Description">The description.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="CompetenceStartDate">The first day of the competence.</param>
/// <param name="CompetenceEndDate">The last day of the competence.</param>
/// <param name="CutoffDate">The cut-off date.</param>
/// <param name="ReversalDate">The reversal date.</param>
/// <param name="TotalDays">The days of the competence.</param>
/// <param name="PeriodDays">The days of the competence inside the fiscal year.</param>
/// <param name="TransitoryDays">The days of the transitory share.</param>
/// <param name="TotalAmount">The total amount with two decimals.</param>
/// <param name="RecognizedAmount">The amount recognised in the fiscal year.</param>
/// <param name="TransitoryAmount">The amount of the transitory share.</param>
/// <param name="IncomeStatementAccountId">The income statement account.</param>
/// <param name="IncomeStatementAccountCode">The code of the income statement account.</param>
/// <param name="IncomeStatementAccountName">The name of the income statement account.</param>
/// <param name="BalanceSheetAccountId">The balance sheet account.</param>
/// <param name="BalanceSheetAccountCode">The code of the balance sheet account.</param>
/// <param name="BalanceSheetAccountName">The name of the balance sheet account.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="Status">The status: calculated, closing_posted or reversal_posted.</param>
/// <param name="ClosingJournalEntryId">The closing entry.</param>
/// <param name="ClosingJournalEntryNumber">The number of the closing entry.</param>
/// <param name="ClosingJournalPostingDate">The posting date of the closing entry.</param>
/// <param name="ClosingJournalStatus">The status of the closing entry.</param>
/// <param name="ReversalJournalEntryId">The reversal entry.</param>
/// <param name="ReversalJournalEntryNumber">The number of the reversal entry.</param>
/// <param name="ReversalJournalPostingDate">The posting date of the reversal entry.</param>
/// <param name="YearlySchedule">The split by fiscal year.</param>
public sealed record AccrualItemDto(
    string ItemKey,
    Guid? AccrualId,
    string AccrualType,
    string SourceType,
    string? SourceDocumentType,
    Guid? SourceDocumentId,
    Guid SourceLineId,
    string? SourceDocumentNumber,
    string? DocumentDate,
    string Description,
    string Currency,
    string CompetenceStartDate,
    string CompetenceEndDate,
    string CutoffDate,
    string ReversalDate,
    int TotalDays,
    int PeriodDays,
    int TransitoryDays,
    string TotalAmount,
    string RecognizedAmount,
    string TransitoryAmount,
    Guid? IncomeStatementAccountId,
    string? IncomeStatementAccountCode,
    string? IncomeStatementAccountName,
    Guid? BalanceSheetAccountId,
    string? BalanceSheetAccountCode,
    string? BalanceSheetAccountName,
    Guid? CostCenterId,
    string Status,
    Guid? ClosingJournalEntryId,
    string? ClosingJournalEntryNumber,
    string? ClosingJournalPostingDate,
    string? ClosingJournalStatus,
    Guid? ReversalJournalEntryId,
    string? ReversalJournalEntryNumber,
    string? ReversalJournalPostingDate,
    IReadOnlyList<AccrualScheduleSlice> YearlySchedule);
