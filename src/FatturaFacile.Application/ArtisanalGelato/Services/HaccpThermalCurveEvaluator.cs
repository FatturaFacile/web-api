// <copyright file="HaccpThermalCurveEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Evaluates pass/fail of a pasteurization or churning lot from its HACCP thermal readings.
/// A pasteurized lot must reach +85 °C, cool to +4 °C within 120 minutes after the last reading at +85 °C,
/// and if any hardening phase reading is present, finish at -18 °C or colder.
/// </summary>
public static class HaccpThermalCurveEvaluator
{
    /// <summary>Minimum pasteurization temperature in degrees Celsius.</summary>
    public const decimal PasteurizationCelsius = 85.0m;

    /// <summary>Maximum cold-chain temperature in degrees Celsius.</summary>
    public const decimal ColdChainCelsius = 4.0m;

    /// <summary>Maximum hardening temperature in degrees Celsius.</summary>
    public const decimal HardeningCelsius = -18.0m;

    /// <summary>Maximum cooling window in minutes from pasteurization to cold-chain temperature.</summary>
    public const int CoolingWindowMinutes = 120;

    /// <summary>Evaluates the given thermal readings.</summary>
    /// <param name="readings">The recorded thermal readings.</param>
    /// <param name="requiresPasteurization">Whether pasteurization (+85 °C to +4 °C) is required.</param>
    /// <returns>The evaluation result.</returns>
    public static GelatoHaccpEvaluation Evaluate(IReadOnlyList<GelatoHaccpReadingDto> readings, bool requiresPasteurization = true)
    {
        ArgumentNullException.ThrowIfNull(readings);

        if (readings.Count == 0)
        {
            return new GelatoHaccpEvaluation(Passed: false, Findings: ["HACCP_NO_READINGS"], PeakCelsius: null, CoolingMinutes: null);
        }

        var points = readings.OrderBy(r => r.At).ToList();
        var findings = new List<string>();
        var peak = points.Max(p => p.TemperatureCelsius);
        int? coolingMinutes = null;

        if (requiresPasteurization)
        {
            var lastHot = points.LastOrDefault(p => p.TemperatureCelsius >= PasteurizationCelsius);
            if (lastHot is null)
            {
                findings.Add("HACCP_PASTEURIZATION_NOT_REACHED");
            }
            else
            {
                var firstCold = points.FirstOrDefault(p => p.At >= lastHot.At && p.TemperatureCelsius <= ColdChainCelsius);
                if (firstCold is null)
                {
                    findings.Add("HACCP_COLD_CHAIN_NOT_REACHED");
                }
                else
                {
                    coolingMinutes = (int)Math.Round((firstCold.At - lastHot.At).TotalMinutes, MidpointRounding.AwayFromZero);
                    if (coolingMinutes > CoolingWindowMinutes)
                    {
                        findings.Add("HACCP_COOLING_TOO_SLOW");
                    }
                }
            }
        }

        var lastHardening = points.LastOrDefault(p => string.Equals(p.Phase, GelatoHaccpPhases.Harden, StringComparison.Ordinal));
        if (lastHardening?.TemperatureCelsius > HardeningCelsius)
        {
            findings.Add("HACCP_HARDENING_NOT_REACHED");
        }

        return new GelatoHaccpEvaluation(findings.Count == 0, findings, peak, coolingMinutes);
    }
}
