// <copyright file="Art36SettlementCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MultiBranch;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Tests of the arithmetic of the Art. 36 settlement.</summary>
public sealed class Art36SettlementCalculatorTests
{
    /// <summary>The pro-rata of the activity applies to the input VAT not yet reduced.</summary>
    [Fact]
    public void SettleActivity_AppliesTheProRataOnce()
    {
        var figures = Art36SettlementCalculator.SettleActivity(1000m, 500m, 220m, 100m, 50m, 11m);

        Assert.Equal(111m, figures.Vp5InputVatRegistered);
        Assert.Equal(61m, figures.Vp5InputVatDeducted);
        Assert.Equal(50m, figures.InputVatNotDeductible);
        Assert.Equal(159m, figures.Balance);
    }

    /// <summary>Interest, minimum payment and credit are consolidated.</summary>
    /// <param name="output">The output VAT.</param>
    /// <param name="periodType">The periodicity.</param>
    /// <param name="period">The period.</param>
    /// <param name="due">The amount to pay.</param>
    /// <param name="carried">The debit carried forward.</param>
    /// <param name="credit">The credit.</param>
    [Theory]
    [InlineData(100, "monthly", 3, 100, 0, 0)]
    [InlineData(100, "quarterly", 1, 101, 0, 0)]
    [InlineData(100, "quarterly", 4, 100, 0, 0)]
    [InlineData(25.81, "monthly", 1, 0, 25.81, 0)]
    [InlineData(25.82, "monthly", 1, 25.82, 0, 0)]
    [InlineData(-40, "quarterly", 2, 0, 0, 40)]
    public void Consolidate_ComputesThePayment(double output, string periodType, int period, double due, double carried, double credit)
    {
        var figures = Art36SettlementCalculator.SettleActivity(0m, 0m, Math.Round((decimal)output, 8, MidpointRounding.ToEven), 0m, 100m, 0m);

        var result = Art36SettlementCalculator.Consolidate([figures], periodType, period, 0m, 0m);

        Assert.Equal(Math.Round((decimal)due, 8, MidpointRounding.ToEven), result.F24.AmountDue);
        Assert.Equal(Math.Round((decimal)carried, 8, MidpointRounding.ToEven), result.F24.CarriedForwardDebit);
        Assert.Equal(Math.Round((decimal)credit, 8, MidpointRounding.ToEven), result.F24.AmountCredit);
        Assert.Equal(due > 0, result.F24.Payable);
    }

    /// <summary>The tax code follows the period.</summary>
    /// <param name="periodType">The periodicity.</param>
    /// <param name="period">The period.</param>
    /// <param name="expected">The tax code.</param>
    [Theory]
    [InlineData("monthly", 1, "6001")]
    [InlineData("monthly", 12, "6012")]
    [InlineData("quarterly", 2, "6032")]
    [InlineData("quarterly", 4, "6099")]
    public void F24TaxCode_FollowsThePeriod(string periodType, int period, string expected) =>
        Assert.Equal(expected, Art36SettlementCalculator.F24TaxCode(periodType, period));
}
