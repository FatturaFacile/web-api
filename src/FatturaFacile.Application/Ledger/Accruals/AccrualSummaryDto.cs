// <copyright file="AccrualSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The year-end accruals and deferrals workbench (Laravel "AccrualScheduleService::summary"): the totals and the filtered rows.
/// </summary>
/// <param name="FiscalYear">The fiscal year, when one exists; a window of the calendar year is used otherwise.</param>
/// <param name="YearLabel">The label of the year.</param>
/// <param name="CutoffDate">The cut-off date: the last day of the fiscal window.</param>
/// <param name="ReversalDate">The day after the cut-off.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="Kpis">The totals.</param>
/// <param name="Items">The rows after the filters.</param>
public sealed record AccrualSummaryDto(
    AccrualFiscalYearDto? FiscalYear,
    string YearLabel,
    string CutoffDate,
    string ReversalDate,
    string Currency,
    AccrualKpisDto Kpis,
    IReadOnlyList<AccrualItemDto> Items);
