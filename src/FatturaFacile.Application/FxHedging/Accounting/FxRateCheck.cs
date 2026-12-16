// <copyright file="FxRateCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>What a strategy needs to validate an intercompany interest rate (Laravel "RateCheckInput").</summary>
/// <param name="AppliedRatePercent">The rate that is applied, in percent per year.</param>
/// <param name="Direction">The direction seen from the Swiss company, one of the safe harbour directions.</param>
/// <param name="Currency">The currency of the financing.</param>
/// <param name="Year">The fiscal year.</param>
/// <param name="AveragePrincipal">The principal the rate is charged on.</param>
/// <param name="YearFraction">The part of the year the interest runs for.</param>
/// <param name="MinLendingRate">The minimum rate of an advance to a related party, when published.</param>
/// <param name="MaxBorrowingRate">The maximum rate of a loan from a related party, when published.</param>
/// <param name="CircularReference">The circular the safe harbour rate comes from.</param>
/// <param name="RateKnown">Whether the safe harbour rate of the year is stored.</param>
public sealed record FxRateCheck(
    decimal AppliedRatePercent,
    string Direction,
    string Currency,
    int Year,
    decimal AveragePrincipal,
    decimal YearFraction,
    decimal? MinLendingRate,
    decimal? MaxBorrowingRate,
    string? CircularReference,
    bool RateKnown);
