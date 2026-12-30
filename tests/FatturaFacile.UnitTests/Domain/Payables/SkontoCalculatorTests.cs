// <copyright file="SkontoCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class SkontoCalculatorTests
{
    private static readonly DateOnly Document = new(2026, 3, 1);

    [Fact]
    public void Calculate_WithoutTerms_ReportsNothing()
    {
        var result = SkontoCalculator.Calculate(null, Document, 100m, isCreditNote: false, hasPayments: false, new DateOnly(2026, 3, 5));

        Assert.False(result.Eligible);
        Assert.False(result.HasTerms);
        Assert.Equal((0m, 100m, 100m), (result.SavingsAmount, result.NetPayableWithSkonto, result.StandardAmount));
        Assert.Null(result.DeadlineDate);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(101, 10)]
    [InlineData(2, -1)]
    public void Calculate_WithUnusableTerms_ReportsNothing(int percentage, int days)
    {
        var result = SkontoCalculator.Calculate(new SkontoTerms(percentage, days, null, SkontoSources.Document), Document, 100m, false, false, Document);

        Assert.False(result.HasTerms);
        Assert.False(result.Eligible);
    }

    [Fact]
    public void Calculate_InsideTheDeadline_EarnsTheDiscount()
    {
        var terms = new SkontoTerms(2m, 10, 30, SkontoSources.SupplierAgreement);

        var result = SkontoCalculator.Calculate(terms, Document, 1000m, false, false, new DateOnly(2026, 3, 8));

        Assert.True(result.Eligible);
        Assert.True(result.HasTerms);
        Assert.Equal((2m, new DateOnly(2026, 3, 11), 3), (result.Percentage, result.DeadlineDate, result.DaysRemaining));
        Assert.Equal((20m, 980m, 1000m), (result.SavingsAmount, result.NetPayableWithSkonto, result.StandardAmount));
        Assert.Equal((SkontoSources.SupplierAgreement, 30), (result.TermsSource, result.NetDays));
    }

    [Fact]
    public void Calculate_OnTheDeadline_StillEarnsTheDiscount()
    {
        var result = SkontoCalculator.Calculate(new SkontoTerms(2m, 10, null, SkontoSources.Document), Document, 100m, false, false, new DateOnly(2026, 3, 11));

        Assert.True(result.Eligible);
        Assert.Equal(0, result.DaysRemaining);
    }

    [Fact]
    public void Calculate_AfterTheDeadline_KeepsTheTermsButNoSaving()
    {
        var result = SkontoCalculator.Calculate(new SkontoTerms(2m, 10, null, SkontoSources.Document), Document, 100m, false, false, new DateOnly(2026, 3, 12));

        Assert.False(result.Eligible);
        Assert.True(result.HasTerms);
        Assert.Equal((-1, 0m, 100m), (result.DaysRemaining, result.SavingsAmount, result.NetPayableWithSkonto));
    }

    [Fact]
    public void Calculate_ForACreditNote_NeverEarnsTheDiscount()
    {
        var result = SkontoCalculator.Calculate(new SkontoTerms(2m, 10, null, SkontoSources.Document), Document, 100m, isCreditNote: true, hasPayments: false, Document);

        Assert.False(result.Eligible);
    }

    [Fact]
    public void Calculate_AfterAPartialPayment_NeverEarnsTheDiscount()
    {
        var result = SkontoCalculator.Calculate(new SkontoTerms(2m, 10, null, SkontoSources.Document), Document, 100m, isCreditNote: false, hasPayments: true, Document);

        Assert.False(result.Eligible);
    }

    [Fact]
    public void Calculate_WithNothingOpen_EarnsNothing()
    {
        var result = SkontoCalculator.Calculate(new SkontoTerms(2m, 10, null, SkontoSources.Document), Document, 0m, false, false, Document);

        Assert.False(result.Eligible);
        Assert.Equal(0m, result.SavingsAmount);
    }

    [Fact]
    public void Calculate_WithADiscountBelowTheCent_EarnsNothing()
    {
        var result = SkontoCalculator.Calculate(new SkontoTerms(0.01m, 10, null, SkontoSources.Document), Document, 0.10m, false, false, Document);

        Assert.False(result.Eligible);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(0.5, true)]
    [InlineData(100, true)]
    [InlineData(100.01, false)]
    public void Terms_AreUsableForAPercentageInRange(double percentage, bool expected) =>
        Assert.Equal(expected, new SkontoTerms(Math.Round((decimal)percentage, 8, MidpointRounding.ToEven), 5, null, SkontoSources.PaymentTerm).IsUsable);
}
