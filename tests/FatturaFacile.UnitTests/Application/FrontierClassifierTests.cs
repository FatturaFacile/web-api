// <copyright file="FrontierClassifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The classification of the frontier workers of the Italy-Switzerland agreement.</summary>
public sealed class FrontierClassifierTests
{
    private static readonly FrontierRules Rules = FrontierRules.Default;

    /// <summary>A worker employed before the cut-off date without interruption is in the old regime.</summary>
    [Fact]
    public void Worker_EmployedBeforeTheCutOff_IsInTheOldRegime()
    {
        var result = FrontierClassifier.Classify(Eligible() with { ContinuousSince = new DateOnly(2019, 1, 1) }, Rules);

        Assert.Equal(PayrollFrontierRegimes.Old, result.SuggestedRegime);
        Assert.Equal(PayrollFrontierRegimes.Old, result.EffectiveRegime);
        Assert.True(result.RegimeMatches);
        Assert.Empty(result.Issues);
    }

    /// <summary>The continuity date wins over the start of the status.</summary>
    [Fact]
    public void ContinuousSince_WinsOverTheStatusDate()
    {
        var input = Eligible() with { ContinuousSince = new DateOnly(2019, 1, 1), StatusValidFrom = new DateOnly(2024, 5, 1) };

        Assert.Equal(PayrollFrontierRegimes.Old, FrontierClassifier.Classify(input, Rules).SuggestedRegime);
    }

    /// <summary>A worker hired after the cut-off date is in the new regime.</summary>
    [Fact]
    public void Worker_HiredAfterTheCutOff_IsInTheNewRegime()
    {
        var result = FrontierClassifier.Classify(Eligible() with { StatusValidFrom = new DateOnly(2024, 2, 1) }, Rules);

        Assert.Equal(PayrollFrontierRegimes.New, result.SuggestedRegime);
        Assert.Equal(["hired_after_transition"], result.Issues);
    }

    /// <summary>A worker without a date of the status is in the new regime and the anomaly is reported.</summary>
    [Fact]
    public void Worker_WithoutDates_IsInTheNewRegime()
    {
        var result = FrontierClassifier.Classify(Eligible(), Rules);

        Assert.Equal(PayrollFrontierRegimes.New, result.SuggestedRegime);
        Assert.Equal(["status_date_missing"], result.Issues);
    }

    /// <summary>An interrupted employment moves the worker to the new regime.</summary>
    [Fact]
    public void InterruptedEmployment_IsInTheNewRegime()
    {
        var result = FrontierClassifier.Classify(Eligible() with { ContinuousSince = new DateOnly(2019, 1, 1), EmploymentInterrupted = true }, Rules);

        Assert.Equal(PayrollFrontierRegimes.New, result.SuggestedRegime);
        Assert.Equal(["continuity_interrupted"], result.Issues);
    }

    /// <summary>A worker who is not resident in Italy is not covered.</summary>
    [Fact]
    public void Worker_ResidentElsewhere_IsNotCovered()
    {
        var result = FrontierClassifier.Classify(Eligible() with { ResidenceCountry = "CH" }, Rules);

        Assert.Equal(PayrollFrontierRegimes.NotCovered, result.SuggestedRegime);
        Assert.Equal(["residence_not_italy"], result.Issues);
    }

    /// <summary>The country of residence and the canton are compared without regard to case.</summary>
    [Fact]
    public void Country_AndCanton_IgnoreTheCase()
    {
        var result = FrontierClassifier.Classify(Eligible() with { ResidenceCountry = "it", WorkCanton = "ti", ContinuousSince = new DateOnly(2019, 1, 1) }, Rules);

        Assert.Equal(PayrollFrontierRegimes.Old, result.SuggestedRegime);
    }

    /// <summary>Every condition of the definition has its own anomaly code.</summary>
    [Fact]
    public void EachCondition_HasItsOwnAnomaly()
    {
        var result = FrontierClassifier.Classify(
            new FrontierEligibilityInput("CH", "GE", "B", ReturnsDaily: false, NightsAway: 46, MunicipalityInZone: false),
            Rules);

        Assert.Equal(PayrollFrontierRegimes.NotCovered, result.EffectiveRegime);
        Assert.Equal(
            ["residence_not_italy", "canton_not_border", "permit_not_g", "municipality_outside_zone", "not_daily_return", "nights_away_exceeded"],
            result.Issues);
    }

    /// <summary>A canton that is not given is not a border canton.</summary>
    [Fact]
    public void MissingCanton_IsNotABorderCanton()
    {
        var result = FrontierClassifier.Classify(Eligible() with { WorkCanton = null }, Rules);

        Assert.Contains("canton_not_border", result.Issues);
    }

    /// <summary>A municipality whose position is unknown is reported but does not exclude the worker.</summary>
    [Fact]
    public void UnknownMunicipality_IsReported_ButCovered()
    {
        var result = FrontierClassifier.Classify(Eligible() with { MunicipalityInZone = null, ContinuousSince = new DateOnly(2019, 1, 1) }, Rules);

        Assert.Equal(PayrollFrontierRegimes.Old, result.SuggestedRegime);
        Assert.Equal(["municipality_unverified"], result.Issues);
    }

    /// <summary>The permit may be missing; only another permit than G excludes the worker.</summary>
    [Fact]
    public void Permit_MayBeMissing()
    {
        Assert.DoesNotContain("permit_not_g", FrontierClassifier.Classify(Eligible() with { PermitType = null }, Rules).Issues);
        Assert.DoesNotContain("permit_not_g", FrontierClassifier.Classify(Eligible() with { PermitType = "g" }, Rules).Issues);
    }

    /// <summary>A stored regime wins over the suggested one and the difference is reported.</summary>
    [Fact]
    public void StoredRegime_WinsOverTheSuggestedOne()
    {
        var result = FrontierClassifier.Classify(Eligible() with { ContinuousSince = new DateOnly(2019, 1, 1), StoredRegime = PayrollFrontierRegimes.New }, Rules);

        Assert.Equal(PayrollFrontierRegimes.Old, result.SuggestedRegime);
        Assert.Equal(PayrollFrontierRegimes.New, result.EffectiveRegime);
        Assert.False(result.RegimeMatches);
        Assert.Equal(["regime_mismatch"], result.Issues);
    }

    /// <summary>The tariff letter of the withholding tax is checked against the regime in force.</summary>
    [Fact]
    public void Tariff_IsCheckedAgainstTheRegime()
    {
        var old = Eligible() with { ContinuousSince = new DateOnly(2019, 1, 1) };

        Assert.Empty(FrontierClassifier.Classify(old with { TariffLetter = "a" }, Rules).Issues);
        Assert.Equal(["tariff_mismatch"], FrontierClassifier.Classify(old with { TariffLetter = "R" }, Rules).Issues);
        Assert.Empty(FrontierClassifier.Classify(old with { TariffLetter = string.Empty }, Rules).Issues);
        Assert.Empty(FrontierClassifier.Classify(old with { TariffLetter = null }, Rules).Issues);

        var current = Eligible() with { StatusValidFrom = new DateOnly(2024, 2, 1) };
        Assert.Equal(["hired_after_transition"], FrontierClassifier.Classify(current with { TariffLetter = "S" }, Rules).Issues);
        Assert.Equal(["hired_after_transition", "tariff_mismatch"], FrontierClassifier.Classify(current with { TariffLetter = "A" }, Rules).Issues);

        var outside = FrontierClassifier.Classify(Eligible() with { ResidenceCountry = "CH", TariffLetter = "A" }, Rules);
        Assert.DoesNotContain("tariff_mismatch", outside.Issues);
    }

    /// <summary>The rules of a year can move the cut-off date and the border cantons.</summary>
    [Fact]
    public void Rules_CanBeOverridden()
    {
        var rules = Rules with { TransitionalTo = new DateOnly(2025, 1, 1), BorderCantons = ["GE"] };

        var result = FrontierClassifier.Classify(Eligible() with { WorkCanton = "GE", StatusValidFrom = new DateOnly(2024, 6, 1) }, rules);

        Assert.Equal(PayrollFrontierRegimes.Old, result.SuggestedRegime);
        Assert.Contains("canton_not_border", FrontierClassifier.Classify(Eligible(), rules).Issues);
    }

    /// <summary>The classifier rejects missing arguments.</summary>
    [Fact]
    public void Classify_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => FrontierClassifier.Classify(null!, Rules));
        Assert.Throws<ArgumentNullException>(() => FrontierClassifier.Classify(Eligible(), null!));
    }

    private static FrontierEligibilityInput Eligible() =>
        new("IT", "TI", "G", ReturnsDaily: true, NightsAway: 0, MunicipalityInZone: true);
}
