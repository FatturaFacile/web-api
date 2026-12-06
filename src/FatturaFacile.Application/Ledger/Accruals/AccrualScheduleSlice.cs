// <copyright file="AccrualScheduleSlice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The part of the coverage that falls in one fiscal year, with the share of the amount it carries.
/// </summary>
/// <param name="Label">The label of the year, as "2026" or "2026/27".</param>
/// <param name="StartDate">The first day of the part.</param>
/// <param name="EndDate">The last day of the part.</param>
/// <param name="Days">The days of the part, both ends included.</param>
/// <param name="Amount">The share of the amount, with two decimals.</param>
/// <param name="IsCurrentYear">Whether the part is in the fiscal year of the cut-off.</param>
/// <param name="IsFuture">Whether the part is after the fiscal year of the cut-off.</param>
public sealed record AccrualScheduleSlice(string Label, string StartDate, string EndDate, int Days, string Amount, bool IsCurrentYear, bool IsFuture);
