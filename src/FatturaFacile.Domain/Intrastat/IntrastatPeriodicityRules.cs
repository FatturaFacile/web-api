// <copyright file="IntrastatPeriodicityRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The thresholds that decide the periodicity of the INTRA lists and which data they carry, on quarterly totals in euro.</summary>
public static class IntrastatPeriodicityRules
{
    /// <summary>Sales of goods and services rendered are quarterly while no quarter exceeds this amount.</summary>
    public const long SalesQuarterlyCeiling = 50_000;

    /// <summary>Monthly sales of goods carry statistical data from this quarterly amount.</summary>
    public const long SalesStatisticalDataThreshold = 100_000;

    /// <summary>Services received need a monthly list from this quarterly amount.</summary>
    public const long ServicesReceivedMonthlyThreshold = 100_000;

    /// <summary>Goods purchases need a monthly list from this quarterly amount, for periods from 2026.</summary>
    public const long GoodsPurchasesMonthlyThreshold = 2_000_000;

    /// <summary>Goods purchases need a monthly list from this quarterly amount, for the periods of 2022 to 2025.</summary>
    public const long GoodsPurchasesMonthlyThresholdUntil2025 = 350_000;

    /// <summary>Annual flows of goods above which the extra statistical data are due.</summary>
    public const long AnnualFlowsForExtendedStatistics = 20_000_000;

    /// <summary>Gets the threshold of the goods purchases of a year.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The threshold in euro.</returns>
    public static long GoodsPurchasesThreshold(int year) => year >= 2026 ? GoodsPurchasesMonthlyThreshold : GoodsPurchasesMonthlyThresholdUntil2025;
}
