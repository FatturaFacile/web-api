// <copyright file="InverseNormal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The inverse normal.</summary>
public static class InverseNormal
{
    private const double Low = 0.02425;
    private static readonly double[] CentralNumerator = [-3.969683028665376e+01, 2.209460984245205e+02, -2.759285104469687e+02, 1.383577518672690e+02, -3.066479806614716e+01, 2.506628277459239e+00];
    private static readonly double[] CentralDenominator = [-5.447609879822406e+01, 1.615858368580409e+02, -1.556989798598866e+02, 6.680131188771972e+01, -1.328068155288572e+01];
    private static readonly double[] TailNumerator = [-7.784894002430293e-03, -3.223964580411365e-01, -2.400758277161838e+00, -2.549732539343734e+00, 4.374664141464968e+00, 2.938163982698783e+00];
    private static readonly double[] TailDenominator = [7.784695709041462e-03, 3.224671290700398e-01, 2.445134137142996e+00, 3.754408661907416e+00];

    /// <summary>Runs the quantile operation.</summary>
    /// <param name="probability">The probability.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The probability is not strictly between 0 and 1.</exception>
    public static double Quantile(double probability)
    {
        if (probability is <= 0 or >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(probability), probability, "The probability must be strictly between 0 and 1.");
        }

        if (probability < Low)
        {
            return Tail(Math.Sqrt(-2 * Math.Log(probability)));
        }

        if (probability > 1 - Low)
        {
            return -Tail(Math.Sqrt(-2 * Math.Log(1 - probability)));
        }

        var q = probability - 0.5;
        var r = q * q;
        var numerator = (((((((((CentralNumerator[0] * r) + CentralNumerator[1]) * r) + CentralNumerator[2]) * r) + CentralNumerator[3]) * r) + CentralNumerator[4]) * r) + CentralNumerator[5];
        var denominator = (((((((((CentralDenominator[0] * r) + CentralDenominator[1]) * r) + CentralDenominator[2]) * r) + CentralDenominator[3]) * r) + CentralDenominator[4]) * r) + 1;
        return numerator * q / denominator;
    }

    /// <summary>Runs the z score for service level operation.</summary>
    /// <param name="serviceLevelPct">The service level pct.</param>
    /// <returns>The result.</returns>
    public static double ZScoreForServiceLevel(double serviceLevelPct) => Quantile(Math.Clamp(serviceLevelPct, 0.01, 99.9999) / 100);

    private static double Tail(double q)
    {
        var numerator = (((((((((TailNumerator[0] * q) + TailNumerator[1]) * q) + TailNumerator[2]) * q) + TailNumerator[3]) * q) + TailNumerator[4]) * q) + TailNumerator[5];
        var denominator = (((((((TailDenominator[0] * q) + TailDenominator[1]) * q) + TailDenominator[2]) * q) + TailDenominator[3]) * q) + 1;
        return numerator / denominator;
    }
}
