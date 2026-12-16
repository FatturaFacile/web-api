// <copyright file="BookDepreciationCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Depreciation;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The depreciation periods and the period charge of an asset book.</summary>
public sealed class BookDepreciationCalculatorTests
{
    private static readonly DateOnly Start = new(2027, 1, 1);

    [Fact]
    public void Period_IsParsedFromItsCode()
    {
        var month = DepreciationPeriod.TryParse("2027-03", "monthly")!;
        var quarter = DepreciationPeriod.TryParse("2027-Q2", "quarterly")!;
        var year = DepreciationPeriod.TryParse("2027", "yearly")!;

        Assert.Equal((new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), 1), (month.Start, month.End, month.Months));
        Assert.Equal((new DateOnly(2027, 4, 1), new DateOnly(2027, 6, 30), 3), (quarter.Start, quarter.End, quarter.Months));
        Assert.Equal((new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31), 12), (year.Start, year.End, year.Months));
    }

    [Theory]
    [InlineData("2027-13", "monthly")]
    [InlineData("2027", "monthly")]
    [InlineData("2027-Q5", "quarterly")]
    [InlineData("27", "yearly")]
    [InlineData("2027", "weekly")]
    public void Period_IsNullForAMalformedCode(string code, string type)
        => Assert.Null(DepreciationPeriod.TryParse(code, type));

    [Fact]
    public void Period_ContainsADate_AndMovesToTheNextOne()
    {
        var quarter = DepreciationPeriod.Containing(new DateOnly(2027, 5, 17), "quarterly");
        var month = DepreciationPeriod.Containing(new DateOnly(2027, 12, 5), "monthly");
        var fallback = DepreciationPeriod.Containing(new DateOnly(2027, 12, 5), "other");

        Assert.Equal("2027-Q2", quarter.Code);
        Assert.Equal("2028-01", month.Next().Code);
        Assert.Equal("2027", fallback.Code);
        Assert.True(quarter.Contains(new DateOnly(2027, 6, 30)));
        Assert.False(quarter.Contains(new DateOnly(2027, 7, 1)));
        Assert.True(quarter.EndsBefore(new DateOnly(2027, 7, 1)));
        Assert.False(quarter.EndsBefore(new DateOnly(2027, 6, 30)));
        Assert.Throws<ArgumentNullException>(() => DepreciationPeriod.TryParse(null!, "monthly"));
        Assert.Throws<ArgumentNullException>(() => DepreciationPeriod.TryParse("2027", null!));
        Assert.Throws<ArgumentNullException>(() => DepreciationPeriod.Containing(Start, null!));
    }

    [Fact]
    public void StraightLine_ChargesTheBaseOverTheLife()
    {
        var book = Book();

        Assert.Equal(180m, BookDepreciationCalculator.PeriodCharge(book, Year(2027)));
        Assert.Equal(15m, BookDepreciationCalculator.PeriodCharge(book, Month(2027, 3)));
        Assert.Equal(0m, BookDepreciationCalculator.PeriodCharge(book, Year(2026)));
        Assert.Equal(20m, BookDepreciationCalculator.AnnualRatePercent(book));
        Assert.Equal(100m, BookDepreciationCalculator.FloorValue(book));
    }

    [Fact]
    public void StraightLine_UsesTheRate_WhenTheBookHasOne()
    {
        var book = Book();
        book.RatePercent = 25m;

        Assert.Equal(225m, BookDepreciationCalculator.PeriodCharge(book, Year(2027)));
        Assert.Equal(25m, BookDepreciationCalculator.AnnualRatePercent(book));
    }

    [Fact]
    public void Rate_IsDerivedFromAnEmptyLife()
    {
        var book = Book();
        book.UsefulLifeMonths = 0;

        Assert.Equal(1200m, BookDepreciationCalculator.AnnualRatePercent(book));
    }

    [Fact]
    public void FirstPeriod_IsProRatedByTheConvention()
    {
        var monthly = Book();
        monthly.DepreciationStartDate = new DateOnly(2027, 3, 16);
        var daily = Book();
        daily.DepreciationStartDate = new DateOnly(2027, 3, 16);
        daily.ProRataConvention = "daily";
        var full = Book();
        full.DepreciationStartDate = new DateOnly(2027, 3, 16);
        full.ProRataConvention = "full";

        Assert.Equal(150m, BookDepreciationCalculator.PeriodCharge(monthly, Year(2027)));
        Assert.Equal(15m, BookDepreciationCalculator.PeriodCharge(monthly, Month(2027, 3)));
        Assert.Equal(7.74m, BookDepreciationCalculator.PeriodCharge(daily, Month(2027, 3)));
        Assert.Equal(180m, BookDepreciationCalculator.PeriodCharge(full, Year(2027)));
    }

    [Fact]
    public void HalfYear_HalvesTheFirstYear_ForTheBooksThatAskForIt()
    {
        var book = Book();
        book.DepreciationStartDate = new DateOnly(2027, 3, 1);
        book.FirstYearHalfRate = true;
        var regime = Book();
        regime.FiscalRegime = "it_dm_1988";
        regime.ProRataConvention = "bogus";

        Assert.Equal(90m, BookDepreciationCalculator.PeriodCharge(book, Year(2027)));
        Assert.Equal(180m, BookDepreciationCalculator.PeriodCharge(book, Year(2028)));
        Assert.Equal(90m, BookDepreciationCalculator.PeriodCharge(regime, Year(2027)));
    }

    [Fact]
    public void ImmediateExpensing_ChargesTheWholeRemainder()
    {
        var flagged = Book();
        flagged.ImmediateExpensing = true;
        var method = Book();
        method.DepreciationMethod = "immediate_expensing";
        var regime = Book();
        regime.FiscalRegime = "ch_afc_immediate";

        Assert.Equal(900m, BookDepreciationCalculator.PeriodCharge(flagged, Month(2027, 1)));
        Assert.Equal(900m, BookDepreciationCalculator.PeriodCharge(method, Month(2027, 1)));
        Assert.Equal(900m, BookDepreciationCalculator.PeriodCharge(regime, Month(2027, 1)));
    }

    [Fact]
    public void Declining_AppliesTheFactorOfTheMethod()
    {
        var declining = Book();
        declining.DepreciationMethod = "declining_balance";
        declining.RatePercent = 20m;
        declining.SwitchToStraightLine = false;
        var doubled = Book();
        doubled.DepreciationMethod = "double_declining_balance";
        doubled.RatePercent = 20m;
        doubled.SwitchToStraightLine = false;
        var custom = Book();
        custom.DepreciationMethod = "declining_balance";
        custom.RatePercent = 20m;
        custom.DecliningBalanceFactor = 1.5m;
        custom.SwitchToStraightLine = false;
        var degressive = Book();
        degressive.DepreciationMethod = "declining_balance";
        degressive.RatePercent = 20m;
        degressive.FiscalRegime = "ch_afc_degressive";

        Assert.Equal(200m, BookDepreciationCalculator.PeriodCharge(declining, Year(2027)));
        Assert.Equal(400m, BookDepreciationCalculator.PeriodCharge(doubled, Year(2027)));
        Assert.Equal(300m, BookDepreciationCalculator.PeriodCharge(custom, Year(2027)));
        Assert.Equal(200m, BookDepreciationCalculator.PeriodCharge(degressive, Year(2027)));
    }

    [Fact]
    public void Declining_SwitchesToStraightLine_WhenItChargesMore()
    {
        var book = Book();
        book.DepreciationMethod = "declining_balance";
        book.RatePercent = 20m;
        book.NetBookValue = 400m;
        var exhausted = Book();
        exhausted.DepreciationMethod = "declining_balance";
        exhausted.RatePercent = 20m;
        exhausted.NetBookValue = 400m;

        Assert.Equal(150m, BookDepreciationCalculator.PeriodCharge(book, Year(2030)));
        Assert.Equal(300m, BookDepreciationCalculator.PeriodCharge(exhausted, Year(2032)));
    }

    [Fact]
    public void UnitsOfProduction_FollowTheUnitsProduced()
    {
        var book = Book();
        book.DepreciationMethod = "units_of_production";
        book.TotalExpectedUnits = 1000m;
        var unknown = Book();
        unknown.DepreciationMethod = "units_of_production";

        Assert.Equal(90m, BookDepreciationCalculator.PeriodCharge(book, Year(2027), 100m));
        Assert.Equal(0m, BookDepreciationCalculator.PeriodCharge(book, Year(2027), -5m));
        Assert.Equal(0m, BookDepreciationCalculator.PeriodCharge(unknown, Year(2027), 100m));
    }

    [Fact]
    public void Charge_IsZero_WithoutAStartDateOrARemainder()
    {
        var undated = Book();
        undated.DepreciationStartDate = null;
        var spent = Book();
        spent.NetBookValue = 100m;
        var unknownMethod = Book();
        unknownMethod.DepreciationMethod = "mystery";

        Assert.Equal(0m, BookDepreciationCalculator.PeriodCharge(undated, Year(2027)));
        Assert.Equal(0m, BookDepreciationCalculator.PeriodCharge(spent, Year(2027)));
        Assert.Equal(180m, BookDepreciationCalculator.PeriodCharge(unknownMethod, Year(2027)));
    }

    [Fact]
    public void FloorValue_NeverGoesBelowTheProMemoriaValue()
    {
        var book = Book();
        book.ProMemoriaValue = 150m;

        Assert.Equal(150m, BookDepreciationCalculator.FloorValue(book));
    }

    [Fact]
    public void Projection_RunsUntilTheFloorIsReached_WithoutChangingTheBook()
    {
        var book = Book();

        var rows = BookDepreciationCalculator.Project(book, Year(2027));
        var skipped = BookDepreciationCalculator.Project(book, Year(2025));
        var limited = BookDepreciationCalculator.Project(book, Year(2027), maxPeriods: 2);

        Assert.Equal(5, rows.Count);
        Assert.Equal(("2027", 1000m, 180m, 820m, 180m), (rows[0].PeriodCode, rows[0].OpeningBookValue, rows[0].DepreciationAmount, rows[0].ClosingBookValue, rows[0].AccumulatedDepreciation));
        Assert.Equal((100m, 900m), (rows[^1].ClosingBookValue, rows[^1].AccumulatedDepreciation));
        Assert.Equal(1000m, book.NetBookValue);
        Assert.Equal("2027", skipped[0].PeriodCode);
        Assert.Equal(2, limited.Count);
        Assert.Throws<ArgumentNullException>(() => BookDepreciationCalculator.Project(null!, Year(2027)));
        Assert.Throws<ArgumentNullException>(() => BookDepreciationCalculator.Project(book, null!));
        Assert.Throws<ArgumentNullException>(() => BookDepreciationCalculator.PeriodCharge(null!, Year(2027)));
        Assert.Throws<ArgumentNullException>(() => BookDepreciationCalculator.PeriodCharge(book, null!));
        Assert.Throws<ArgumentNullException>(() => BookDepreciationCalculator.FloorValue(null!));
        Assert.Throws<ArgumentNullException>(() => BookDepreciationCalculator.AnnualRatePercent(null!));
    }

    [Fact]
    public void Projection_StopsWhenNothingIsLeftToCharge()
    {
        var book = Book();
        book.NetBookValue = 100m;

        var row = Assert.Single(BookDepreciationCalculator.Project(book, Year(2027)));

        Assert.Equal((0m, 100m), (row.DepreciationAmount, row.ClosingBookValue));
    }

    private static DepreciationPeriod Year(int value) => DepreciationPeriod.Containing(new DateOnly(value, 1, 1), "yearly");

    private static DepreciationPeriod Month(int value, int number) => DepreciationPeriod.Containing(new DateOnly(value, number, 1), "monthly");

    private static AssetBook Book() => new()
    {
        DepreciationMethod = "straight_line",
        UsefulLifeMonths = 60,
        DepreciationStartDate = Start,
        Cost = 1000m,
        SalvageValue = 100m,
        DepreciableBase = 900m,
        NetBookValue = 1000m,
    };
}
