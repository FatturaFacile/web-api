// <copyright file="ProRataSplitCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.UnitTests.TaxEngine;

/// <summary>Tests of the pro rata temporis allocation.</summary>
public sealed class ProRataSplitCalculatorTests
{
    private static readonly TaxCodeData Code = new(
        "CH-STD",
        "CH",
        TaxCategories.Standard,
        0,
        new Dictionary<string, string>(StringComparer.Ordinal),
        new Dictionary<string, string>(StringComparer.Ordinal),
        [
            new TaxEngineVatRateInterval { ValidFrom = new DateOnly(2018, 1, 1), ValidTo = new DateOnly(2023, 12, 31), Rate = 7.7m },
            new TaxEngineVatRateInterval { ValidFrom = new DateOnly(2024, 1, 1), Rate = 8.1m },
        ]);

    /// <summary>Half a year on each side gives 180 units each and the francs are rounded to 0.05.</summary>
    [Fact]
    public void Split_Month30_AllocatesByThirtyDayMonths()
    {
        var result = ProRataSplitCalculator.Split(Code, new DateOnly(2023, 7, 1), new DateOnly(2024, 6, 30), 1000.01m, "CHF", TaxAllocationMethods.Month30);

        Assert.True(result.IsProRataSplit);
        Assert.Equal(360, result.TotalUnits);
        Assert.Equal(500.01m, result.Lines[0].NetAmount);
        Assert.Equal(500.00m, result.Lines[1].NetAmount);
        Assert.Equal(38.50m, result.Lines[0].VatAmount);
        Assert.Equal(40.50m, result.Lines[1].VatAmount);
        Assert.Equal(new DateOnly(2024, 1, 1), Assert.Single(result.BoundaryDates));
    }

    /// <summary>A single day inside one interval gives one line.</summary>
    [Fact]
    public void Split_SingleInterval_GivesOneLine()
    {
        var result = ProRataSplitCalculator.Split(Code, new DateOnly(2024, 3, 1), new DateOnly(2024, 3, 1), 100m, "EUR", TaxAllocationMethods.DayCount);

        Assert.False(result.IsProRataSplit);
        Assert.Equal(1, Assert.Single(result.Lines).Days);
        Assert.Equal(8.10m, result.TotalVatAmount);
    }

    /// <summary>A day without a rate is refused.</summary>
    [Fact]
    public void Split_GapInHistory_Throws() =>
        Assert.Throws<BusinessRuleViolationException>(() => ProRataSplitCalculator.Split(Code, new DateOnly(2010, 1, 1), new DateOnly(2010, 1, 2), 1m, "EUR", TaxAllocationMethods.DayCount));
}
