// <copyright file="AccrualCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The competence split of an amount over the fiscal years, the figures of the preview (Laravel "AccrualCalculator::calculate").
/// </summary>
/// <param name="AccrualType">The type, stated or inferred; <see langword="null"/> when no transitory adjustment applies.</param>
/// <param name="TotalAmount">The total amount, with two decimals.</param>
/// <param name="CoverageStart">The first day of the coverage.</param>
/// <param name="CoverageEnd">The last day of the coverage.</param>
/// <param name="CutoffDate">The cut-off date: the last day of the fiscal window.</param>
/// <param name="ReversalDate">The day after the cut-off.</param>
/// <param name="TotalDays">The days of the coverage.</param>
/// <param name="PeriodDays">The days of the coverage inside the fiscal window.</param>
/// <param name="TransitoryDays">The days of the transitory share.</param>
/// <param name="RecognizedAmount">The amount recognised in the fiscal window, with two decimals.</param>
/// <param name="TransitoryAmount">The amount of the transitory share, with two decimals.</param>
/// <param name="YearlySchedule">The split by fiscal year.</param>
public sealed record AccrualCalculation(
    string? AccrualType,
    string TotalAmount,
    string CoverageStart,
    string CoverageEnd,
    string CutoffDate,
    string ReversalDate,
    int TotalDays,
    int PeriodDays,
    int TransitoryDays,
    string RecognizedAmount,
    string TransitoryAmount,
    IReadOnlyList<AccrualScheduleSlice> YearlySchedule);
