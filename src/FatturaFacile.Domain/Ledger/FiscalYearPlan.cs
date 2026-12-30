// <copyright file="FiscalYearPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The dates of one fiscal year of a calendar and of its periods.
/// </summary>
/// <param name="FiscalYear">The number of the year: the calendar year in which it ends.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day.</param>
/// <param name="Periods">The periods by number.</param>
public sealed record FiscalYearPlan(int FiscalYear, DateOnly StartDate, DateOnly EndDate, IReadOnlyList<CalendarPeriodSpan> Periods);
