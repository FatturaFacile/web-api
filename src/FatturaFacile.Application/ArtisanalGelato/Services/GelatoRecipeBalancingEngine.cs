// <copyright file="GelatoRecipeBalancingEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Recipes;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Deterministic physico-chemical balancing engine for gelato, sorbet, semifreddo and ganache mixes,
/// matching Laravel's "RecipeBalancingEngine".
/// </summary>
public static class GelatoRecipeBalancingEngine
{
    /// <summary>Milk salts and lactose PAC contribution factor per gram of SLNG.</summary>
    public const decimal MilkSaltsFactor = 0.54m;

    /// <summary>Lactose crystallization divisor: SLNG max = (100 - total solids %) / 6.9.</summary>
    public const decimal LactoseDivisor = 6.9m;

    /// <summary>Cryoscopic freezing point depression per sucrose gram per kg water.</summary>
    public const decimal CryoscopicPerSucroseGramPerKgWater = 0.005434m;

    /// <summary>Default liquid mix density in kg/L.</summary>
    public const decimal DefaultMixDensityKgPerL = 1.09m;

    /// <summary>Estimated unfreezable (bound) water per gram of SLNG and fiber.</summary>
    public const decimal BoundWaterPerGram = 0.3m;

    /// <summary>Gets the standard freezing curve temperatures in degrees Celsius.</summary>
    public static IReadOnlyList<int> CurveTemperatures { get; } = [-10, -11, -12, -13, -14, -15, -16, -17, -18];

    /// <summary>Computes the full physico-chemical metrics and traffic-light evaluation for the given ingredient lines.</summary>
    /// <param name="lines">The exploded ingredient lines.</param>
    /// <param name="category">The recipe category.</param>
    /// <param name="options">Optional yield, density and portion costing parameters.</param>
    /// <returns>The computed balancing metrics.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">Thrown when category, weights or total weight are invalid.</exception>
    public static GelatoBalancingMetricsDto Analyze(
        IReadOnlyList<GelatoBalancingLine> lines,
        string category,
        GelatoBalancingOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(lines);
        if (!GelatoRecipeCategories.IsValid(category))
        {
            throw ArtisanalGelatoErrors.RuleViolation($"Unknown recipe '{nameof(category)}': {category}.");
        }

        options ??= new GelatoBalancingOptions();
        long totalMicro = 0;
        long podSum = 0;
        long pacSum = 0;
        long milkFatSum = 0;
        long otherFatSum = 0;
        long slngSum = 0;
        long solidsSum = 0;
        long waterSum = 0;
        long fiberSum = 0;
        long costSum = 0;

        foreach (var line in lines)
        {
            var grams = Micro(line.Grams);
            if (grams < 0)
            {
                throw ArtisanalGelatoErrors.RuleViolation("Ingredient weights cannot be negative.");
            }

            totalMicro += grams;
            var solids = Micro(line.TotalSolidsPercent);
            var water = line.WaterPercent.HasValue ? Micro(line.WaterPercent.Value) : 100_000_000L - solids;

            podSum += grams * Micro(line.Pod) / 1_000_000L;
            pacSum += grams * Micro(line.Pac) / 1_000_000L;
            milkFatSum += grams * Micro(line.MilkFatPercent) / 1_000_000L;
            otherFatSum += grams * Micro(line.OtherFatPercent) / 1_000_000L;
            slngSum += grams * Micro(line.SlngPercent) / 1_000_000L;
            fiberSum += grams * Micro(line.FiberPercent) / 1_000_000L;
            solidsSum += grams * solids / 1_000_000L;
            waterSum += grams * water / 1_000_000L;
            costSum += grams * Micro(line.CostPerKg) / 1_000_000L;
        }

        if (totalMicro <= 0)
        {
            throw ArtisanalGelatoErrors.RuleViolation("A recipe needs at least one ingredient with a positive weight.");
        }

        var total = totalMicro / 1_000_000m;
        var podRaw = podSum / 1_000_000m / total * 10m;
        var slngPercent = slngSum / 1_000_000m / total;
        var pacMilkSalts = slngPercent * 10m * MilkSaltsFactor;
        var pac = (pacSum / 1_000_000m / total * 10m) + pacMilkSalts;
        var milkFat = milkFatSum / 1_000_000m / total;
        var otherFat = otherFatSum / 1_000_000m / total;
        var solidsPercent = Math.Min(100m, solidsSum / 1_000_000m / total);
        var waterPercent = Math.Max(0m, Math.Min(100m, waterSum / 1_000_000m / total));
        var fiberPercent = fiberSum / 1_000_000m / total;
        var slngMax = Math.Max(0m, (100m - solidsPercent) / LactoseDivisor);

        var boundWater = Math.Min(waterPercent, (slngPercent + fiberPercent) * BoundWaterPerGram);
        var freezableWater = Math.Max(0m, waterPercent - boundWater);
        var freezingPoint = waterPercent > 0m
            ? -CryoscopicPerSucroseGramPerKgWater * pac * 1000m / (waterPercent * 10m)
            : 0m;

        var curve = new List<GelatoFreezingCurvePointDto>(CurveTemperatures.Count);
        foreach (var temperature in CurveTemperatures)
        {
            var iceFraction = temperature < freezingPoint ? 1m - (freezingPoint / temperature) : 0m;
            iceFraction = Math.Max(0m, Math.Min(1m, iceFraction));
            curve.Add(new GelatoFreezingCurvePointDto
            {
                TemperatureCelsius = temperature,
                IceFractionOfFreezableWater = GelatoMath.Round(iceFraction, 4),
                FrozenWaterPercent = GelatoMath.Round(freezableWater * iceFraction, 2),
                UnfrozenWaterPercent = GelatoMath.Round(waterPercent - (freezableWater * iceFraction), 2),
            });
        }

        var serving = GelatoRecipeCategories.IsFrozen(category)
            ? Math.Max(-20m, Math.Min(-8m, freezingPoint / (1m - GelatoRecipeCategories.TargetIceFraction(category))))
            : 18m;

        var overrun = Math.Max(0m, options.OverrunPercent);
        var density = options.MixDensity > 0m ? options.MixDensity : DefaultMixDensityKgPerL;
        var costPerKg = costSum / 1_000_000m / total;
        var mixLitres = total / 1000m / density;
        var gelatoLitres = mixLitres * (1m + (overrun / 100m));
        var batchCost = costSum / 1_000_000m / 1000m;
        var portion = options.ServingPortionGrams;
        var tub = options.TubWeightGrams;
        var gelatoKgPerLitre = density / (1m + (overrun / 100m));

        var lactoseRisk = ComputeLactoseRisk(slngPercent, slngMax);
        var metrics = new GelatoBalancingMetricsDto
        {
            TotalGrams = GelatoMath.Round(total, 3),
            Pod = GelatoMath.Round(podRaw, 2),
            Pac = GelatoMath.Round(pac, 2),
            PacMilkSalts = GelatoMath.Round(pacMilkSalts, 2),
            MilkFatPercent = GelatoMath.Round(milkFat, 2),
            OtherFatPercent = GelatoMath.Round(otherFat, 2),
            TotalFatPercent = GelatoMath.Round(milkFat + otherFat, 2),
            SlngPercent = GelatoMath.Round(slngPercent, 2),
            SlngMaxSafeThreshold = GelatoMath.Round(slngMax, 2),
            OtherSolidsPercent = GelatoMath.Round(Math.Max(0m, solidsPercent - milkFat - otherFat - slngPercent), 2),
            TotalSolidsPercent = GelatoMath.Round(solidsPercent, 2),
            WaterPercent = GelatoMath.Round(waterPercent, 2),
            BoundWaterPercent = GelatoMath.Round(boundWater, 2),
            FreezableWaterPercent = GelatoMath.Round(freezableWater, 2),
            FreezingPointCelsius = GelatoMath.Round(freezingPoint, 2),
            IdealServingTempCelsius = GelatoMath.Round(serving, 1),
            FreezingCurve = curve,
            LactoseRisk = lactoseRisk,
            OverrunPercent = GelatoMath.Round(overrun, 2),
            Cost = new GelatoCostMetricsDto
            {
                CostPerKg = GelatoMath.Round(costPerKg, 4),
                CostPerGram = GelatoMath.Round(costPerKg / 1000m, 6),
                BatchCost = GelatoMath.Round(batchCost, 2),
                MixLitres = GelatoMath.Round(mixLitres, 3),
                CostPerLitreMix = GelatoMath.Round(batchCost / mixLitres, 4),
                GelatoLitres = GelatoMath.Round(gelatoLitres, 3),
                CostPerLitreGelato = GelatoMath.Round(batchCost / gelatoLitres, 4),
                CostPerTub = GelatoMath.Round(costPerKg * tub / 1000m, 4),
                CostPerPortion = GelatoMath.Round(costPerKg * portion / 1000m, 4),
                PortionsPerLitreGelato = portion > 0m ? GelatoMath.Round(gelatoKgPerLitre * 1000m / portion, 2) : null,
            },
        };

        return metrics with { Evaluation = Evaluate(metrics, category) };
    }

    private static string GetLactoseStatus(decimal slng, decimal slngMax) =>
        slng switch
        {
            _ when slng > slngMax => "EXCEEDED",
            _ when slng >= slngMax * 0.95m => "APPROACHING",
            _ => "OK",
        };

    private static GelatoLactoseRiskDto ComputeLactoseRisk(decimal slng, decimal slngMax)
    {
        var status = GetLactoseStatus(slng, slngMax);
        return new GelatoLactoseRiskDto
        {
            Status = status,
            SlngPercent = GelatoMath.Round(slng, 2),
            SlngMax = GelatoMath.Round(slngMax, 2),
            Margin = GelatoMath.Round(slngMax - slng, 2),
        };
    }

    private static string EvaluateStatus(decimal value, decimal min, decimal max, decimal tolerance) =>
        value switch
        {
            _ when value >= min && value <= max => "OPTIMAL",
            _ when value >= min - tolerance && value <= max + tolerance => "WARNING",
            _ => "OUT_OF_RANGE",
        };

    private static string EvaluateDirection(decimal value, decimal min, decimal max) =>
        value switch
        {
            _ when value < min => "LOW",
            _ when value > max => "HIGH",
            _ => "OK",
        };

    private static GelatoEvaluationDto Evaluate(GelatoBalancingMetricsDto metrics, string category)
    {
        var bands = GelatoRecipeCategories.Bands(category);
        (string Key, decimal Value)[] values =
        [
            ("pod", metrics.Pod),
            ("pac", metrics.Pac),
            ("milk_fat", metrics.MilkFatPercent),
            ("total_fat", metrics.TotalFatPercent),
            ("slng", metrics.SlngPercent),
            ("total_solids", metrics.TotalSolidsPercent),
            ("serving_temp", metrics.IdealServingTempCelsius),
        ];

        var indicators = new Dictionary<string, GelatoEvaluationIndicatorDto>(StringComparer.Ordinal);
        var worst = "OPTIMAL";

        foreach (var (key, value) in values)
        {
            var band = bands[key];
            var min = band[0];
            var max = band[1];
            var tolerance = Math.Max(0.5m, (max - min) * 0.15m);
            var status = EvaluateStatus(value, min, max, tolerance);
            var direction = EvaluateDirection(value, min, max);

            if (string.Equals(key, "slng", StringComparison.Ordinal)
                && !string.Equals(metrics.LactoseRisk.Status, "OK", StringComparison.Ordinal))
            {
                if (string.Equals(metrics.LactoseRisk.Status, "EXCEEDED", StringComparison.Ordinal))
                {
                    status = "OUT_OF_RANGE";
                }
                else if (!string.Equals(status, "OUT_OF_RANGE", StringComparison.Ordinal))
                {
                    status = "WARNING";
                }

                direction = "LACTOSE";
            }

            indicators[key] = new GelatoEvaluationIndicatorDto
            {
                Value = value,
                Min = min,
                Max = max,
                Status = status,
                Diagnostic = $"{key.ToUpperInvariant()}_{direction}",
            };
            worst = Worse(worst, status);
        }

        return new GelatoEvaluationDto
        {
            Overall = worst,
            Indicators = indicators,
        };
    }

    private static string Worse(string current, string candidate) =>
        Rank(candidate) > Rank(current) ? candidate : current;

    private static int Rank(string status) => status switch
    {
        "OUT_OF_RANGE" => 2,
        "WARNING" => 1,
        _ => 0,
    };

    private static long Micro(decimal value) => (long)Math.Round(value * 1_000_000m, MidpointRounding.AwayFromZero);
}
