// <copyright file="FrontierClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// Decides between the old (transitional, taxed only in Switzerland) and the new (concurrent taxation) frontier regime, or
/// neither, from the hire and continuity dates, the Swiss canton of work, the permit, the 20 km zone of the municipality of
/// residence and the daily return. Pure: the rules come in as parameters, the anomalies come out as codes the UI translates.
/// </summary>
public static class FrontierClassifier
{
    /// <summary>Classifies a worker.</summary>
    /// <param name="input">The facts.</param>
    /// <param name="rules">The rules of the year.</param>
    /// <returns>The classification.</returns>
    public static FrontierClassification Classify(FrontierEligibilityInput input, FrontierRules rules)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(rules);
        List<string> issues = [];
        var residentInItaly = string.Equals(input.ResidenceCountry, "IT", StringComparison.OrdinalIgnoreCase);
        var cantonOk = rules.BorderCantons.Contains((input.WorkCanton ?? string.Empty).ToUpperInvariant(), StringComparer.Ordinal);
        var permitOk = input.PermitType is null || string.Equals(input.PermitType, "G", StringComparison.OrdinalIgnoreCase);
        var returnsOk = input.ReturnsDaily != false;
        var nightsOk = input.NightsAway <= rules.MaximumNightsAway;

        AddIf(!residentInItaly, "residence_not_italy", issues);
        AddIf(!cantonOk, "canton_not_border", issues);
        AddIf(!permitOk, "permit_not_g", issues);
        if (input.MunicipalityInZone == false)
        {
            issues.Add("municipality_outside_zone");
        }
        else if (input.MunicipalityInZone is null)
        {
            issues.Add("municipality_unverified");
        }

        AddIf(!returnsOk, "not_daily_return", issues);
        AddIf(!nightsOk, "nights_away_exceeded", issues);

        var covered = residentInItaly && cantonOk && permitOk;
        covered = covered && IsAllowedZone(input) && returnsOk && nightsOk;
        var suggested = covered ? RegimeByDate(input, rules, issues) : PayrollFrontierRegimes.NotCovered;
        var effective = input.StoredRegime ?? suggested;
        AddIf(input.StoredRegime is not null && !string.Equals(input.StoredRegime, suggested, StringComparison.Ordinal), "regime_mismatch", issues);

        var tariff = (input.TariffLetter ?? string.Empty).ToUpperInvariant();
        var expected = effective switch
        {
            PayrollFrontierRegimes.Old => rules.OldRegimeTariffs,
            PayrollFrontierRegimes.New => rules.NewRegimeTariffs,
            _ => null,
        };
        AddIf(expected is not null && tariff.Length > 0 && !expected.Contains(tariff, StringComparer.Ordinal), "tariff_mismatch", issues);

        return new FrontierClassification { SuggestedRegime = suggested, EffectiveRegime = effective, Issues = [.. issues.Distinct(StringComparer.Ordinal)] };
    }

    private static bool IsAllowedZone(FrontierEligibilityInput input) => input.MunicipalityInZone != false;

    private static void AddIf(bool condition, string code, List<string> issues)
    {
        if (condition)
        {
            issues.Add(code);
        }
    }

    private static string RegimeByDate(FrontierEligibilityInput input, FrontierRules rules, List<string> issues)
    {
        var start = input.ContinuousSince ?? input.StatusValidFrom;
        if (start is null)
        {
            issues.Add("status_date_missing");
            return PayrollFrontierRegimes.New;
        }

        if (start.Value > rules.TransitionalTo)
        {
            issues.Add("hired_after_transition");
            return PayrollFrontierRegimes.New;
        }

        if (input.EmploymentInterrupted)
        {
            issues.Add("continuity_interrupted");
            return PayrollFrontierRegimes.New;
        }

        return PayrollFrontierRegimes.Old;
    }
}
