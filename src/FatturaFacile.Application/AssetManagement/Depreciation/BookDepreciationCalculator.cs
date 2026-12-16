// <copyright file="BookDepreciationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>
/// Pure depreciation arithmetic on one asset book, with no persistence (Laravel "DepreciationCalculator"). Rates and conventions come from
/// the book, which takes them from the asset or its category: nothing fiscal is hard-coded here.
/// Straight line charges the depreciable base over the useful life, or the base times the rate when the book has one. Declining balance
/// (and its double variant) charges the net book value times rate times factor, switching to straight line over the remaining life when
/// that charges more. Units of production charges the base times the units of the period over the expected units. The first period
/// follows the pro-rata convention (full, monthly, daily, half_year) and no charge takes the net book value below the salvage value.
/// </summary>
public static class BookDepreciationCalculator
{
    private const int MaxProjectedPeriods = 1200;
    private const int MonthsInYear = 12;
    private const decimal Hundred = 100m;

    private static readonly string[] Methods = ["straight_line", "declining_balance", "double_declining_balance", "units_of_production", "immediate_expensing"];

    private static readonly string[] Conventions = ["full", "monthly", "daily", "half_year"];

    /// <summary>The lowest value the book is depreciated to: the higher of the salvage value and the memorandum value.</summary>
    /// <param name="book">The book.</param>
    /// <returns>The floor.</returns>
    public static decimal FloorValue(AssetBook book)
    {
        ArgumentNullException.ThrowIfNull(book);
        return Math.Max(book.SalvageValue, book.ProMemoriaValue ?? 0m);
    }

    /// <summary>The yearly rate in percent: the rate of the book, else 100 over the useful life in years.</summary>
    /// <param name="book">The book.</param>
    /// <returns>The rate.</returns>
    public static decimal AnnualRatePercent(AssetBook book)
    {
        ArgumentNullException.ThrowIfNull(book);
        return book.RatePercent is > 0m ? book.RatePercent.Value : MonthsInYear * Hundred / Math.Max(1, book.UsefulLifeMonths);
    }

    /// <summary>The depreciation charge of the book for a period, rounded to cents.</summary>
    /// <param name="book">The book.</param>
    /// <param name="period">The period.</param>
    /// <param name="unitsProduced">The units produced in the period (units of production).</param>
    /// <returns>The charge.</returns>
    public static decimal PeriodCharge(AssetBook book, DepreciationPeriod period, decimal unitsProduced = 0m)
    {
        ArgumentNullException.ThrowIfNull(book);
        ArgumentNullException.ThrowIfNull(period);
        var remaining = book.NetBookValue - FloorValue(book);
        if (remaining <= 0m || book.DepreciationStartDate is not { } start || period.EndsBefore(start))
        {
            return 0m;
        }

        if (book.ImmediateExpensing || string.Equals(book.DepreciationMethod, "immediate_expensing", StringComparison.Ordinal) || string.Equals(book.FiscalRegime, "ch_afc_immediate", StringComparison.Ordinal))
        {
            return AssetFormat.Round2(remaining);
        }

        var method = Methods.Contains(book.DepreciationMethod, StringComparer.Ordinal) ? book.DepreciationMethod : "straight_line";
        if (string.Equals(method, "units_of_production", StringComparison.Ordinal))
        {
            var byUnits = book.TotalExpectedUnits > 0m ? book.DepreciableBase * unitsProduced / book.TotalExpectedUnits : 0m;
            return AssetFormat.Round2(Math.Min(remaining, Math.Max(0m, byUnits)));
        }

        var annualRate = AnnualRatePercent(book) / Hundred;
        var annual = string.Equals(method, "straight_line", StringComparison.Ordinal)
            ? StraightLineAnnualCharge(book, annualRate)
            : DecliningAnnualCharge(book, method, annualRate, remaining, period, start);
        var charge = ApplyConvention(book, period, annual, start);
        return AssetFormat.Round2(Math.Min(remaining, Math.Max(0m, charge)));
    }

    /// <summary>
    /// Projects the depreciation of the book from a period on, without persisting anything, until the book is fully depreciated. Units of
    /// production need the expected units of each period.
    /// </summary>
    /// <param name="source">The book; it is left untouched.</param>
    /// <param name="from">The first period.</param>
    /// <param name="maxPeriods">The most periods projected (never more than 1200).</param>
    /// <param name="unitsPerPeriod">The units produced in each period.</param>
    /// <returns>The projected periods.</returns>
    public static IReadOnlyList<ProjectedDepreciation> Project(AssetBook source, DepreciationPeriod from, int maxPeriods = 120, decimal unitsPerPeriod = 0m)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(from);
        var book = Copy(source);
        List<ProjectedDepreciation> rows = [];
        var period = from;
        var limit = Math.Min(maxPeriods, MaxProjectedPeriods);
        for (var index = 0; index < limit; index++)
        {
            var opening = AssetFormat.Round2(book.NetBookValue);
            var charge = PeriodCharge(book, period, unitsPerPeriod);
            if (charge > 0m || rows.Count > 0 || !StartsAfter(book, period))
            {
                book.NetBookValue = AssetFormat.Round2(opening - charge);
                book.AccumulatedDepreciation = AssetFormat.Round2(book.AccumulatedDepreciation + charge);
                book.ConsumedUnits = AssetFormat.Round2(book.ConsumedUnits + unitsPerPeriod);
                rows.Add(new ProjectedDepreciation(period.Code, opening, charge, book.NetBookValue, book.AccumulatedDepreciation));
            }

            if (book.NetBookValue <= FloorValue(book) || (rows.Count > 0 && charge <= 0m))
            {
                break;
            }

            period = period.Next();
        }

        return rows;
    }

    private static AssetBook Copy(AssetBook book) => new()
    {
        AssetId = book.AssetId,
        LedgerType = book.LedgerType,
        DepreciationMethod = book.DepreciationMethod,
        UsefulLifeMonths = book.UsefulLifeMonths,
        RatePercent = book.RatePercent,
        DecliningBalanceFactor = book.DecliningBalanceFactor,
        ProRataConvention = book.ProRataConvention,
        DepreciationStartDate = book.DepreciationStartDate,
        Cost = book.Cost,
        SalvageValue = book.SalvageValue,
        DepreciableBase = book.DepreciableBase,
        AccumulatedDepreciation = book.AccumulatedDepreciation,
        NetBookValue = book.NetBookValue,
        TotalExpectedUnits = book.TotalExpectedUnits,
        ConsumedUnits = book.ConsumedUnits,
        IsFullyDepreciated = book.IsFullyDepreciated,
        FiscalRegime = book.FiscalRegime,
        SwitchToStraightLine = book.SwitchToStraightLine,
        ImmediateExpensing = book.ImmediateExpensing,
        FirstYearHalfRate = book.FirstYearHalfRate,
        ProMemoriaValue = book.ProMemoriaValue,
    };

    private static bool StartsAfter(AssetBook book, DepreciationPeriod period) =>
        book.DepreciationStartDate is { } start && period.EndsBefore(start);

    private static decimal StraightLineAnnualCharge(AssetBook book, decimal annualRate) =>
        book.RatePercent is > 0m ? book.DepreciableBase * annualRate : book.DepreciableBase * MonthsInYear / Math.Max(1, book.UsefulLifeMonths);

    private static decimal DecliningAnnualCharge(AssetBook book, string method, decimal annualRate, decimal remaining, DepreciationPeriod period, DateOnly start)
    {
        var defaultFactor = string.Equals(method, "double_declining_balance", StringComparison.Ordinal) ? 2m : 1m;
        var factor = book.DecliningBalanceFactor is > 0m ? book.DecliningBalanceFactor.Value : defaultFactor;
        var declining = book.NetBookValue * annualRate * factor;
        if (string.Equals(book.FiscalRegime, "ch_afc_degressive", StringComparison.Ordinal) || !book.SwitchToStraightLine)
        {
            return declining;
        }

        var elapsed = Math.Max(0, ((period.Start.Year - start.Year) * MonthsInYear) + period.Start.Month - start.Month);
        var remainingMonths = book.UsefulLifeMonths - elapsed;
        return remainingMonths <= 0 ? remaining * MonthsInYear : Math.Max(declining, remaining * MonthsInYear / remainingMonths);
    }

    private static decimal ApplyConvention(AssetBook book, DepreciationPeriod period, decimal annual, DateOnly start)
    {
        var periodCharge = annual * period.Months / MonthsInYear;
        var convention = book.ProRataConvention is { } sent && Conventions.Contains(sent, StringComparer.Ordinal) ? sent : "monthly";
        if (book.FirstYearHalfRate || string.Equals(book.FiscalRegime, "it_dm_1988", StringComparison.Ordinal))
        {
            convention = "half_year";
        }

        if (string.Equals(convention, "half_year", StringComparison.Ordinal))
        {
            if (period.End.Year != start.Year)
            {
                return periodCharge;
            }

            var firstYearMonths = MonthsInYear - start.Month + 1;
            return annual / 2m * MonthsInService(period, start) / firstYearMonths;
        }

        if (string.Equals(convention, "full", StringComparison.Ordinal) || !period.Contains(start))
        {
            return periodCharge;
        }

        if (string.Equals(convention, "daily", StringComparison.Ordinal))
        {
            var daysInPeriod = period.End.DayNumber - period.Start.DayNumber + 1;
            var daysInService = period.End.DayNumber - start.DayNumber + 1;
            return periodCharge * daysInService / daysInPeriod;
        }

        return periodCharge * MonthsInService(period, start) / period.Months;
    }

    private static int MonthsInService(DepreciationPeriod period, DateOnly start)
    {
        var inside = ((period.End.Year - start.Year) * MonthsInYear) + period.End.Month - start.Month + 1;
        var outside = period.Start >= start ? period.Months : 0;
        return period.Contains(start) ? inside : outside;
    }
}
