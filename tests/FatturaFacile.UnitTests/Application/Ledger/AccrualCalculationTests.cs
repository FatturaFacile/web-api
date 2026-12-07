// <copyright file="AccrualCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualCalculationTests
{
    private static readonly DateOnly YearStart = new(2026, 1, 1);
    private static readonly DateOnly YearEnd = new(2026, 12, 31);

    [Fact]
    public void AccrualAmounts_RoundAndFormatLikeLaravel()
    {
        Assert.Equal(1.01m, AccrualAmounts.Round2(1.005m));
        Assert.Equal(-1.01m, AccrualAmounts.Round2(-1.005m));
        Assert.Equal(1.12345678m, AccrualAmounts.Truncate8(1.123456789m));
        Assert.Equal("1.50", AccrualAmounts.Text(1.5m));
        Assert.Equal("1.5000", AccrualAmounts.Text4(1.5m));
        Assert.Equal("1.50000000", AccrualAmounts.Text8(1.5m));
        Assert.Equal(1.25m, AccrualAmounts.Parse("1.25"));
    }

    [Fact]
    public void InclusiveDays_CountsBothEnds_AndIsZeroWhenTheEndPrecedesTheStart()
    {
        Assert.Equal(31, AccrualCalculator.InclusiveDays(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)));
        Assert.Equal(1, AccrualCalculator.InclusiveDays(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 1)));
        Assert.Equal(0, AccrualCalculator.InclusiveDays(new DateOnly(2026, 3, 2), new DateOnly(2026, 3, 1)));
    }

    [Fact]
    public void OverlapDays_CountsTheDaysInsideTheWindow()
    {
        Assert.Equal(31, AccrualCalculator.OverlapDays(new DateOnly(2026, 3, 1), new DateOnly(2026, 5, 31), YearStart, new DateOnly(2026, 3, 31)));
        Assert.Equal(0, AccrualCalculator.OverlapDays(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31), YearStart, YearEnd));
    }

    [Fact]
    public void Calculate_SplitsAnAmountAcrossTheYearEnd_WithoutLosingACent()
    {
        var result = AccrualCalculator.Calculate(920m, new DateOnly(2026, 11, 1), new DateOnly(2027, 2, 28), YearStart, YearEnd, explicitType: AccrualTypes.PrepaidExpense);

        Assert.Equal((120, 61, 59), (result.TotalDays, result.PeriodDays, result.TransitoryDays));
        Assert.Equal(920m, AccrualAmounts.Parse(result.RecognizedAmount) + AccrualAmounts.Parse(result.TransitoryAmount));
        Assert.Equal("2026-12-31", result.CutoffDate);
    }

    [Fact]
    public void Calculate_AnItemInsideTheYearIsFullyRecognised()
    {
        var result = AccrualCalculator.Calculate(1200m, new DateOnly(2026, 3, 1), new DateOnly(2026, 5, 31), YearStart, YearEnd);

        Assert.Equal((92, 92, 0), (result.TotalDays, result.PeriodDays, result.TransitoryDays));
        Assert.Equal("1200.00", result.RecognizedAmount);
        Assert.Equal("0.00", result.TransitoryAmount);
    }

    [Fact]
    public void LetteringCodes_StartAtAA_AndRoundTrip()
    {
        Assert.Equal("AA", LetteringCodes.Encode(0));
        Assert.Equal("AB", LetteringCodes.Encode(1));
        Assert.Equal("ZZ", LetteringCodes.Encode(675));
        Assert.Equal(0, LetteringCodes.Decode("AA"));
        for (var index = 0L; index < 2000; index++)
        {
            Assert.Equal(index, LetteringCodes.Decode(LetteringCodes.Encode(index)));
        }
    }

    [Fact]
    public void LetteringCodes_GrowToThreeLettersAfterZZ()
    {
        var next = LetteringCodes.Encode(676);

        Assert.Equal(3, next.Length);
        Assert.True(LetteringCodes.Decode(next) > LetteringCodes.Decode("ZZ"));
    }
}
