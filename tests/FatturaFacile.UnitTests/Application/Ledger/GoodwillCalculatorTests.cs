// <copyright file="GoodwillCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GoodwillCalculatorTests
{
    private static readonly DateOnly PeriodEnd = new(2026, 12, 31);
    private readonly Guid _tenant = Guid.NewGuid();

    [Fact]
    public void Compute_AmortisesTheGoodwillStraightLineWithAProRataFirstYear()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);
        var input = Input(group, new DateOnly(2025, 7, 1), 1000m, 1500m);

        var result = GoodwillCalculator.Compute(group, input, PeriodEnd);

        Assert.Equal(1000m, result.FairNetAssets);
        Assert.Equal(1000m, result.AcquiredShare);
        Assert.Equal(1500m, result.Cost);
        Assert.Equal(500m, result.Goodwill);
        Assert.Equal([2025, 2026], result.Schedule.Select(r => r.Year));
        Assert.Equal([50.411m, 100m], result.Schedule.Select(r => r.Amortisation));
        Assert.Equal([449.589m, 349.589m], result.Schedule.Select(r => r.Closing));
        Assert.Equal(500m, result.Schedule[0].Opening);
        Assert.Equal(449.589m, result.Schedule[1].Opening);
    }

    [Fact]
    public void Compute_UsesTheDaysOfALeapYearForTheFirstYear()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);
        var input = Input(group, new DateOnly(2024, 7, 1), 1000m, 1500m);

        var result = GoodwillCalculator.Compute(group, input, new DateOnly(2024, 12, 31));

        Assert.Equal(50.2732m, result.CurrentAmortisation);
    }

    [Fact]
    public void Compute_AmortisesAFullFirstYearWhenTheRuleIsFullYear()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);
        group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.FullYear, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        var input = Input(group, new DateOnly(2025, 7, 1), 1000m, 1500m);

        var result = GoodwillCalculator.Compute(group, input, PeriodEnd);

        Assert.Equal([100m, 100m], result.Schedule.Select(r => r.Amortisation));
        Assert.Equal(300m, result.Closing);
    }

    [Fact]
    public void Compute_DoesNotAmortiseWhenOnlyTheImpairmentIsTested()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillImpairmentOnly, years: 5);
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, _tenant, new DateOnly(2025, 1, 1), 1000m, 1500m);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 30m);

        var result = GoodwillCalculator.Compute(group, new AcquisitionInput(acquisition, [], [impairment], 1m), PeriodEnd);

        Assert.Equal([0m, 0m], result.Schedule.Select(r => r.Amortisation));
        Assert.Equal([0m, 30m], result.Schedule.Select(r => r.Impairment));
        Assert.Equal(470m, result.Closing);
    }

    [Fact]
    public void Compute_AmortisesWithoutYearsAsNothing()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: null);

        var result = GoodwillCalculator.Compute(group, Input(group, new DateOnly(2026, 1, 1), 1000m, 1500m), PeriodEnd);

        Assert.Equal(0m, result.CurrentAmortisation);
        Assert.Equal(500m, result.Closing);
    }

    [Fact]
    public void Compute_DeductsTheImpairmentBeforeTheAmortisation()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);
        group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.FullYear, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, _tenant, new DateOnly(2025, 1, 1), 1000m, 1500m);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 30m);

        var result = GoodwillCalculator.Compute(group, new AcquisitionInput(acquisition, [], [impairment], 1m), PeriodEnd);

        Assert.Equal(100m, result.PriorAmortisation);
        Assert.Equal(100m, result.CurrentAmortisation);
        Assert.Equal(30m, result.CurrentImpairment);
        Assert.Equal(270m, result.Closing);
    }

    [Fact]
    public void Compute_NeverWritesOffMoreThanTheOpeningValue()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 1);
        group.SetPolicies(ConsolidationVocabulary.KeepDifference, ConsolidationVocabulary.GoodwillStraightLine, ConsolidationVocabulary.FullYear, ConsolidationVocabulary.Historical, ConsolidationVocabulary.ConsolidationReserve);
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, _tenant, new DateOnly(2025, 1, 1), 1000m, 1500m);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 10000m);

        var result = GoodwillCalculator.Compute(group, new AcquisitionInput(acquisition, [], [impairment], 1m), PeriodEnd);

        Assert.Equal(500m, result.Schedule[0].Amortisation);
        Assert.Equal(0m, result.Schedule[1].Opening);
        Assert.Equal(0m, result.Schedule[1].Impairment);
        Assert.Equal(0m, result.Schedule[1].Amortisation);
        Assert.Equal(0m, result.Closing);
    }

    [Fact]
    public void Compute_CapsTheImpairmentToTheOpeningValueOfTheYear()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillImpairmentOnly);
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, _tenant, new DateOnly(2026, 1, 1), 1000m, 1500m);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 900m);

        var result = GoodwillCalculator.Compute(group, new AcquisitionInput(acquisition, [], [impairment], 1m), PeriodEnd);

        Assert.Equal(500m, result.CurrentImpairment);
        Assert.Equal(0m, result.Closing);
    }

    [Fact]
    public void Compute_TranslatesTheAmountsWithTheRate()
    {
        var group = ConsolidationEngineFixtures.Group();

        var result = GoodwillCalculator.Compute(group, Input(group, new DateOnly(2026, 1, 1), 1000m, 1500m, rate: 2m), PeriodEnd);

        Assert.Equal(2000m, result.FairNetAssets);
        Assert.Equal(2000m, result.AcquiredShare);
        Assert.Equal(3000m, result.Cost);
        Assert.Equal(1000m, result.Goodwill);
    }

    [Fact]
    public void Compute_TranslatesTheImpairmentsWithTheRate()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillImpairmentOnly);
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, _tenant, new DateOnly(2026, 1, 1), 1000m, 1500m);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 100m);

        var result = GoodwillCalculator.Compute(group, new AcquisitionInput(acquisition, [], [impairment], 2m), PeriodEnd);

        Assert.Equal(200m, result.CurrentImpairment);
        Assert.Equal(800m, result.Closing);
    }

    [Fact]
    public void Compute_AdjustsTheNetAssetsToTheFairValue()
    {
        var group = ConsolidationEngineFixtures.Group();
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, _tenant, new DateOnly(2026, 1, 1), 1000m, 1000m);
        acquisition.Describe(1000m, acquiredPercentage: 80m, inputCurrency: null, expectedFutureCharges: 20m, provisionReleaseYears: null);
        acquisition.SetDeferredTax(recognise: true, rate: 20m);
        var asset = new ConsolidationFairValueAdjustment(acquisition.Id, "FV-A", null, ConsolidationVocabulary.AdjustmentAsset, 200m, null);
        var liability = new ConsolidationFairValueAdjustment(acquisition.Id, "FV-L", null, ConsolidationVocabulary.AdjustmentLiability, 50m, null);

        var result = GoodwillCalculator.Compute(group, new AcquisitionInput(acquisition, [asset, liability], [], 1m), PeriodEnd);

        Assert.Equal(1100m, result.FairNetAssets);
        Assert.Equal(880m, result.AcquiredShare);
        Assert.Equal(120m, result.Goodwill);
    }

    [Theory]
    [InlineData(false, 20)]
    [InlineData(true, null)]
    public void Compute_IgnoresTheDeferredTaxThatIsNotRecognisedOrWithoutRate(bool recognise, int? rate)
    {
        var group = ConsolidationEngineFixtures.Group();
        var acquisition = ConsolidationEngineFixtures.Acquisition(group, _tenant, new DateOnly(2026, 1, 1), 1000m, 1000m);
        acquisition.SetDeferredTax(recognise, rate);
        var asset = new ConsolidationFairValueAdjustment(acquisition.Id, "FV-A", null, ConsolidationVocabulary.AdjustmentAsset, 200m, null);

        var result = GoodwillCalculator.Compute(group, new AcquisitionInput(acquisition, [asset], [], 1m), PeriodEnd);

        Assert.Equal(1200m, result.FairNetAssets);
    }

    [Fact]
    public void Compute_HasNoGoodwillWhenTheCostIsUnknown()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);

        var result = GoodwillCalculator.Compute(group, Input(group, new DateOnly(2026, 1, 1), 1000m, cost: null), PeriodEnd);

        Assert.Equal(0m, result.Goodwill);
        Assert.Equal(result.AcquiredShare, result.Cost);
        Assert.Empty(result.Schedule);
    }

    [Fact]
    public void Compute_KeepsTheNegativeGoodwillWithoutSchedule()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);

        var result = GoodwillCalculator.Compute(group, Input(group, new DateOnly(2026, 1, 1), 1000m, 800m), PeriodEnd);

        Assert.Equal(-200m, result.Goodwill);
        Assert.Empty(result.Schedule);
    }

    [Fact]
    public void Compute_HasNoScheduleForAnAcquisitionAfterThePeriod()
    {
        var group = ConsolidationEngineFixtures.Group(ConsolidationVocabulary.GoodwillStraightLine, years: 5);

        var result = GoodwillCalculator.Compute(group, Input(group, new DateOnly(2026, 1, 1), 1000m, 1500m), new DateOnly(2025, 12, 31));

        Assert.Equal(500m, result.Goodwill);
        Assert.Empty(result.Schedule);
        Assert.Equal(0m, result.Closing);
    }

    [Fact]
    public void Compute_RejectsNullArguments()
    {
        var group = ConsolidationEngineFixtures.Group();

        _ = Assert.Throws<ArgumentNullException>(() => GoodwillCalculator.Compute(null!, Input(group, PeriodEnd, 1m, 1m), PeriodEnd));
        _ = Assert.Throws<ArgumentNullException>(() => GoodwillCalculator.Compute(group, null!, PeriodEnd));
    }

    private AcquisitionInput Input(ConsolidationGroup group, DateOnly date, decimal netAssets, decimal? cost, decimal rate = 1m) =>
        new(ConsolidationEngineFixtures.Acquisition(group, _tenant, date, netAssets, cost), [], [], rate);
}
