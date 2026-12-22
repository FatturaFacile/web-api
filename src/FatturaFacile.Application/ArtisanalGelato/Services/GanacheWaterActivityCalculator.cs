// <copyright file="GanacheWaterActivityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Ganache;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Computes water activity ("a_w") and estimated shelf life of a ganache or filling using the Norrish equation:
/// "a_w = X_w * exp(-(sum_i sqrt(K_i) * X_i)^2)".
/// </summary>
public static class GanacheWaterActivityCalculator
{
    private const double WaterMolarMass = 18.015;

    private static readonly IReadOnlyDictionary<string, (double MolarMass, double K)> Solutes =
        new Dictionary<string, (double MolarMass, double K)>(StringComparer.Ordinal)
        {
            [GelatoSoluteClasses.Sucrose] = (342.30, 6.47),
            [GelatoSoluteClasses.Glucose] = (180.16, 2.25),
            [GelatoSoluteClasses.Invert] = (180.16, 2.20),
            [GelatoSoluteClasses.Sorbitol] = (182.17, 0.45),
        };

    /// <summary>
    /// Calculates the water percentage, water activity, shelf life and risk band for the given ingredient lines.
    /// </summary>
    /// <param name="lines">The exploded ingredient lines.</param>
    /// <returns>The ganache water activity calculation result.</returns>
    /// <exception cref="BusinessRuleViolationException">Thrown when an ingredient weight is negative or total weight is not positive.</exception>
    public static GanacheCalculationDto Calculate(IReadOnlyList<GelatoEngineLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        var total = 0.0;
        var water = 0.0;
        var solutes = Solutes.Keys.ToDictionary(k => k, _ => 0.0, StringComparer.Ordinal);

        foreach (var line in lines)
        {
            var grams = (double)line.Grams;
            if (grams < 0)
            {
                throw ArtisanalGelatoErrors.RuleViolation("Ingredient weights cannot be negative.");
            }

            total += grams;
            water += grams * (double)line.WaterPercent / 100.0;

            if (solutes.ContainsKey(line.SoluteClass))
            {
                solutes[line.SoluteClass] += grams * (double)line.SugarPercent / 100.0;
            }
        }

        if (total <= 0)
        {
            throw ArtisanalGelatoErrors.RuleViolation("A ganache needs at least one ingredient with a positive weight.");
        }

        var waterMoles = water / WaterMolarMass;
        var moles = solutes.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value / Solutes[kvp.Key].MolarMass,
            StringComparer.Ordinal);

        var soluteMoles = moles.Values.Sum();
        var waterActivity = 1.0;

        if (waterMoles + soluteMoles > 0 && waterMoles > 0)
        {
            var denominator = waterMoles + soluteMoles;
            var weighted = moles.Sum(kvp => Math.Sqrt(Solutes[kvp.Key].K) * kvp.Value / denominator);
            waterActivity = waterMoles / denominator * Math.Exp(-(weighted * weighted));
        }
        else if (waterMoles <= 0)
        {
            waterActivity = 0.0;
        }

        var roundedAw = GelatoMath.Round(waterActivity, 3);
        var (days, band) = ShelfLife(roundedAw);
        var roundedSolutes = solutes.ToDictionary(
            kvp => kvp.Key,
            kvp => GelatoMath.Round(kvp.Value, 2),
            StringComparer.Ordinal);

        return new GanacheCalculationDto(
            GelatoMath.Round(water / total * 100.0, 2),
            roundedAw,
            days,
            band,
            roundedSolutes);
    }

    /// <summary>
    /// Maps a water activity value to its shelf life days and microbial risk band.
    /// </summary>
    /// <param name="waterActivity">The water activity ("a_w").</param>
    /// <returns>The shelf life in days and risk band name.</returns>
    public static (int Days, string Band) ShelfLife(decimal waterActivity) => waterActivity switch
    {
        < 0.70m => (365, "stable"),
        < 0.80m => (180, "low"),
        < 0.85m => (60, "moderate"),
        < 0.90m => (21, "elevated"),
        < 0.95m => (7, "high"),
        _ => (3, "critical"),
    };
}
