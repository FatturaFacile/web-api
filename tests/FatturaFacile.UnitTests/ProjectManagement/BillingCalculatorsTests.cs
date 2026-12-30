// <copyright file="BillingCalculatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The arithmetic and the fiscal rules of the project billing engine.</summary>
public sealed class BillingCalculatorsTests
{
    /// <summary>A partial certificate recoups the advance in proportion and withholds the retention on the gross.</summary>
    [Fact]
    public void Sal_Partial_RecoupsTheAdvanceInProportion()
    {
        var figures = SalCalculator.Compute(100_000m, 30m, 0m, 0m, 10_000m, 0m, 5m);

        Assert.NotNull(figures);
        Assert.Equal(30_000m, figures.CumulativeGrossEarnedValue);
        Assert.Equal(30_000m, figures.CurrentPeriodGrossSal);
        Assert.Equal(3000m, figures.AdvanceDeductionAmount);
        Assert.Equal(1500m, figures.GuaranteeRetentionWithheld);
        Assert.Equal(27_000m, figures.InvoiceAmount);
        Assert.Equal(25_500m, figures.NetBillableAmount);
        Assert.False(figures.IsFinal);
    }

    /// <summary>The final certificate recoups all of the advance that is left.</summary>
    [Fact]
    public void Sal_Final_RecoupsWhatRemains()
    {
        var figures = SalCalculator.Compute(100_000m, 100m, 80m, 80_000m, 10_000m, 8000m, 5m);

        Assert.NotNull(figures);
        Assert.True(figures.IsFinal);
        Assert.Equal(20_000m, figures.CurrentPeriodGrossSal);
        Assert.Equal(2000m, figures.AdvanceDeductionAmount);
        Assert.Equal(18_000m, figures.InvoiceAmount);
        Assert.Equal(1000m, figures.GuaranteeRetentionWithheld);
        Assert.Equal(17_000m, figures.NetBillableAmount);
    }

    /// <summary>The deduction never exceeds the gross of the period.</summary>
    [Fact]
    public void Sal_DeductionIsBoundedByTheGross()
    {
        var figures = SalCalculator.Compute(1000m, 100m, 99m, 990m, 500m, 0m, 0m);

        Assert.NotNull(figures);
        Assert.Equal(10m, figures.CurrentPeriodGrossSal);
        Assert.Equal(10m, figures.AdvanceDeductionAmount);
        Assert.Equal(0m, figures.InvoiceAmount);
    }

    /// <summary>A contract without value, a completion that does not advance or goes past 100% has no certificate.</summary>
    /// <param name="value">The contract value.</param>
    /// <param name="cumulative">The cumulative completion.</param>
    /// <param name="previous">The previous completion.</param>
    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(1000, 101, 0)]
    [InlineData(1000, 40, 40)]
    [InlineData(1000, 30, 40)]
    public void Sal_InvalidProgress_ReturnsNothing(double value, double cumulative, double previous) =>
        Assert.Null(SalCalculator.Compute(Math.Round((decimal)value, 8, MidpointRounding.ToEven), Math.Round((decimal)cumulative, 8, MidpointRounding.ToEven), Math.Round((decimal)previous, 8, MidpointRounding.ToEven), 0m, 0m, 0m, 0m));

    /// <summary>The markup applies to the cost and rounds to cents.</summary>
    [Fact]
    public void WithMarkup_RoundsToCents()
    {
        Assert.Equal(110m, TimeAndMaterialsCalculator.WithMarkup(100m, 10m));
        Assert.Equal(35.83m, TimeAndMaterialsCalculator.WithMarkup(33.33m, 7.5m));
        Assert.Equal(50m, TimeAndMaterialsCalculator.WithMarkup(50m, 0m));
    }

    /// <summary>Without a cap every line is billed.</summary>
    [Fact]
    public void ApplyCap_WithoutCap_BillsEverything()
    {
        var result = TimeAndMaterialsCalculator.ApplyCap([10.005m, 20m], capAmount: null, alreadyBilled: 500m);

        Assert.Equal([10.01m, 20m], result.Billed);
        Assert.Equal(0m, result.CappedOut);
    }

    /// <summary>The cap cuts the line that crosses it and drops the lines after it.</summary>
    [Fact]
    public void ApplyCap_CutsAtTheCap()
    {
        var result = TimeAndMaterialsCalculator.ApplyCap([100m, 50m, 30m], 120m, 0m);

        Assert.Equal([100m, 20m, 0m], result.Billed);
        Assert.Equal(60m, result.CappedOut);
    }

    /// <summary>A cap already reached bills nothing.</summary>
    [Fact]
    public void ApplyCap_AlreadyReached_BillsNothing()
    {
        var result = TimeAndMaterialsCalculator.ApplyCap([100m, 50m], 120m, 150m);

        Assert.Equal([0m, 0m], result.Billed);
        Assert.Equal(150m, result.CappedOut);
    }

    /// <summary>The Swiss franc implies the Swiss rules, anything else the Italian ones.</summary>
    /// <param name="currency">The currency.</param>
    /// <param name="expected">The jurisdiction.</param>
    [Theory]
    [InlineData("CHF", "CH")]
    [InlineData("chf", "CH")]
    [InlineData("EUR", "IT")]
    [InlineData("USD", "IT")]
    public void DefaultJurisdiction_FollowsTheCurrency(string currency, string expected) =>
        Assert.Equal(expected, BillingRules.DefaultJurisdiction(currency));

    /// <summary>The retention is the stated one, else the statutory one of an Italian public contract, else none.</summary>
    [Fact]
    public void EffectiveRetentionPercent_FollowsTheContract()
    {
        Assert.Equal(7m, BillingRules.EffectiveRetentionPercent(Contract("IT", retention: 7m, cig: "ABCDE12345")));
        Assert.Equal(BillingRules.PublicProcurementRetentionPercent, BillingRules.EffectiveRetentionPercent(Contract("IT", retention: 0m, cig: "ABCDE12345")));
        Assert.Equal(0m, BillingRules.EffectiveRetentionPercent(Contract("IT", retention: 0m, cig: null)));
        Assert.Equal(0m, BillingRules.EffectiveRetentionPercent(Contract("CH", retention: 0m, cig: "ABCDE12345")));
        Assert.Equal(10m, BillingRules.EffectiveRetentionPercent(Contract("ch", retention: 10m, cig: null)));
    }

    /// <summary>Only a Swiss contract is not Italian: an unknown jurisdiction falls back to Italy.</summary>
    [Fact]
    public void IsItalian_FallsBackToItaly()
    {
        Assert.True(BillingRules.IsItalian(Contract("IT")));
        Assert.True(BillingRules.IsItalian(Contract("XX")));
        Assert.False(BillingRules.IsItalian(Contract("CH")));
        Assert.False(BillingRules.IsItalian(Contract("ch")));
    }

    /// <summary>The advance is the amount when stated, else the percentage of the value.</summary>
    [Fact]
    public void AdvanceTotal_PrefersTheAmount()
    {
        Assert.Equal(2500m, new PrjBillingContract { ContractTotalValue = 10_000m, AdvancePaymentPercent = 25m }.AdvanceTotal());
        Assert.Equal(900m, new PrjBillingContract { ContractTotalValue = 10_000m, AdvancePaymentPercent = 25m, AdvancePaymentAmount = 900m }.AdvanceTotal());
        Assert.Equal(0m, new PrjBillingContract().AdvanceTotal());
    }

    /// <summary>The billing models say what they bill.</summary>
    [Fact]
    public void Models_SayWhatTheyBill()
    {
        Assert.True(PrjBillingVocabulary.BillsTimeAndMaterials(PrjBillingVocabulary.TimeAndMaterials));
        Assert.True(PrjBillingVocabulary.BillsTimeAndMaterials(PrjBillingVocabulary.PrepaidRetainer));
        Assert.True(PrjBillingVocabulary.BillsTimeAndMaterials(PrjBillingVocabulary.Hybrid));
        Assert.False(PrjBillingVocabulary.BillsTimeAndMaterials(PrjBillingVocabulary.FixedMilestone));
        Assert.True(PrjBillingVocabulary.BillsMilestones(PrjBillingVocabulary.FixedMilestone));
        Assert.True(PrjBillingVocabulary.BillsMilestones(PrjBillingVocabulary.Hybrid));
        Assert.False(PrjBillingVocabulary.BillsMilestones(PrjBillingVocabulary.SalProgress));
        Assert.True(PrjBillingVocabulary.BillsProgress(PrjBillingVocabulary.SalProgress));
        Assert.True(PrjBillingVocabulary.BillsProgress(PrjBillingVocabulary.Hybrid));
        Assert.False(PrjBillingVocabulary.BillsProgress(PrjBillingVocabulary.TimeAndMaterials));
    }

    /// <summary>The life cycle of a contract moves forward, a closed contract is final.</summary>
    [Fact]
    public void NextStatuses_FollowTheLifeCycle()
    {
        Assert.Equal(["active", "closed"], PrjBillingVocabulary.NextStatuses("draft"));
        Assert.Equal(["on_hold", "completed", "closed"], PrjBillingVocabulary.NextStatuses("active"));
        Assert.Equal(["active", "closed"], PrjBillingVocabulary.NextStatuses("on_hold"));
        Assert.Equal(["closed", "active"], PrjBillingVocabulary.NextStatuses("completed"));
        Assert.Empty(PrjBillingVocabulary.NextStatuses("closed"));
        Assert.Empty(PrjBillingVocabulary.NextStatuses("unknown"));
    }

    /// <summary>Only an active contract can be billed.</summary>
    [Fact]
    public void IsBillable_NeedsAnActiveContract()
    {
        Assert.True(new PrjBillingContract { BillingStatus = PrjBillingVocabulary.ContractActive }.IsBillable);
        Assert.False(new PrjBillingContract().IsBillable);
    }

    private static PrjBillingContract Contract(string jurisdiction, decimal retention = 0m, string? cig = null) =>
        new() { FiscalJurisdiction = jurisdiction, RetentionGuaranteePercent = retention, Cig = cig };
}
