// <copyright file="RunAllocationEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.UnitTests.Application.TransferPricing;

/// <summary>Covers the cost plus engine, the classifier and the penny reconciliation.</summary>
public sealed class RunAllocationEngineTests
{
    private static readonly Guid Center = Guid.NewGuid();

    private static readonly IReadOnlyDictionary<string, RunOverride> NoOverrides = new Dictionary<string, RunOverride>(StringComparer.Ordinal);

    /// <summary>The parts of a split add up to the amount.</summary>
    [Fact]
    public void Split_AddsUpToTheCent()
    {
        Assert.Equal([33.34m, 33.33m, 33.33m], LargestRemainder.Split(100m, [1m, 1m, 1m]));
        Assert.Equal([-33.34m, -33.33m, -33.33m], LargestRemainder.Split(-100m, [1m, 1m, 1m]));
        Assert.Equal([0m, 0m], LargestRemainder.Split(100m, [0m, 0m]));
    }

    /// <summary>The mark-up applies to the eligible base only.</summary>
    [Fact]
    public void Allocate_ExcludesShareholderCosts_AndPassesThroughWithoutMarkup()
    {
        RunCost[] costs = [Cost("a", "Support", 1000m), Cost("b", "Board meeting", 400m), Cost("c", "Rebilled at cost", 200m)];

        var allocation = RunAllocationEngine.Allocate(costs, [Agreement("A")], 1m, NoOverrides);
        var figures = RunFigures.Of(allocation.Lines);

        Assert.Equal(1600m, allocation.TotalRaw);
        Assert.Equal((400m, 200m, 1000m, 50m, 1250m), (figures.Excluded, figures.PassThrough, figures.Eligible, figures.Markup, figures.Recharge));
    }

    /// <summary>Costs are split by the driver and converted; an override keeps the original treatment.</summary>
    [Fact]
    public void Allocate_SplitsByDriver_AndAppliesOverrides()
    {
        var overrides = new Dictionary<string, RunOverride>(StringComparer.Ordinal) { ["a"] = new("PASS_THROUGH_NO_MARKUP", "Third party") };

        var allocation = RunAllocationEngine.Allocate([Cost("a", "Support", 100m)], [Agreement("A", value: 3m), Agreement("B", value: 1m)], 2m, overrides);

        Assert.Equal([150m, 50m], allocation.Lines.Select(l => l.AllocatedBaseAmount));
        Assert.All(allocation.Lines, l => Assert.Equal("ELIGIBLE_INDIRECT", l.OriginalClassification));
        Assert.All(allocation.Lines, l => Assert.Equal(0m, l.MarkupAmount));
        Assert.Equal(75m, allocation.Lines[0].DriverSharePct);
    }

    /// <summary>A cost outside the shared centers of an agreement is not charged to it.</summary>
    [Fact]
    public void Allocate_SkipsOtherCostCenters()
    {
        var allocation = RunAllocationEngine.Allocate([Cost("a", "Support", 100m) with { CostCenterId = Guid.NewGuid() }], [Agreement("A")], 1m, NoOverrides);

        Assert.Empty(allocation.Lines);
        Assert.Equal(0m, allocation.TotalRaw);
    }

    /// <summary>The drivers must be uniform, positive, certified and complete.</summary>
    [Fact]
    public void DriverWeights_AreChecked()
    {
        Assert.Equal("agreements_required", Code([]));
        Assert.Equal("mixed_drivers", Code([Agreement("A"), Agreement("B", driver: "REVENUE")]));
        Assert.Equal("driver_value_missing", Code([Agreement("A", value: 0m)]));
        Assert.Equal("driver_not_certified", Code([Agreement("A", certified: null)]));
        Assert.Equal("custom_key_not_100", Code([Agreement("A", value: 60m, driver: "CUSTOM_KEY")]));
    }

    /// <summary>Rules win over keywords; the nature decides direct or indirect.</summary>
    /// <param name="field">The matched field.</param>
    /// <param name="expected">The matched value.</param>
    [Theory]
    [InlineData("keyword", "board")]
    [InlineData("nature_type", "direct_labor")]
    [InlineData("source_type", "payroll")]
    [InlineData("account_code", "6000")]
    public void Classify_UsesTheRules(string field, string expected)
    {
        var cost = Cost("a", "Board meeting", 1m) with { NatureType = "direct_labor", SourceType = "payroll", AccountCode = "6000" };
        var rule = new CostClassificationRule(new Dictionary<string, string>(StringComparer.Ordinal) { [field] = expected }, "PASS_THROUGH_NO_MARKUP");

        Assert.Equal("PASS_THROUGH_NO_MARKUP", CostClassifier.Classify(cost, [rule]));
        Assert.Equal("SHAREHOLDER_COST_EXCLUDED", CostClassifier.Classify(cost, []));
        Assert.Equal("ELIGIBLE_DIRECT", CostClassifier.Classify(cost with { Description = null }, []));
    }

    private static RunCost Cost(string id, string description, decimal amount) =>
        new(id, "manual_analytical", Center, "6000", "services", description, new DateOnly(2026, 1, 15), amount);

    private static TransferPricingAgreement Agreement(string code, decimal value = 10m, string driver = "HEADCOUNT", string? certified = "2026-01-01") => new()
    {
        ContractCode = code,
        AllocationDriver = driver,
        MarkupPercentage = 5m,
        SharedCostCenterIds = [Center],
        DriverCertifiedValues = new DriverCertification(value, "CFO", certified, Period: null, Source: null),
    };

    private static string Code(IReadOnlyList<TransferPricingAgreement> agreements) =>
        Assert.Throws<BusinessRuleViolationException>(() => RunAllocationEngine.DriverWeights(agreements)).Code;
}
