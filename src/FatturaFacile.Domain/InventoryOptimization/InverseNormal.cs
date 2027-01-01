// <copyright file="InverseNormal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The inverse normal.</summary>
public static class InverseNormal
{
    private const double Low = 0.02425;
    private static readonly double[] s_a = [-3.969683028665376e+01, 2.209460984245205e+02, -2.759285104469687e+02, 1.383577518672690e+02, -3.066479806614716e+01, 2.506628277459239e+00];
    private static readonly double[] s_b = [-5.447609879822406e+01, 1.615858368580409e+02, -1.556989798598866e+02, 6.680131188771972e+01, -1.328068155288572e+01];
    private static readonly double[] s_c = [-7.784894002430293e-03, -3.223964580411365e-01, -2.400758277161838e+00, -2.549732539343734e+00, 4.374664141464968e+00, 2.938163982698783e+00];
    private static readonly double[] s_d = [7.784695709041462e-03, 3.224671290700398e-01, 2.445134137142996e+00, 3.754408661907416e+00];

    /// <summary>Runs the quantile operation.</summary>
    /// <param name="probability">The probability.</param>
    /// <returns>The result.</returns>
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
        var numerator = (((((((((s_a[0] * r) + s_a[1]) * r) + s_a[2]) * r) + s_a[3]) * r) + s_a[4]) * r) + s_a[5];
        var denominator = (((((((((s_b[0] * r) + s_b[1]) * r) + s_b[2]) * r) + s_b[3]) * r) + s_b[4]) * r) + 1;
        return numerator * q / denominator;
    }

    /// <summary>Runs the z score for service level operation.</summary>
    /// <param name="serviceLevelPct">The service level pct.</param>
    /// <returns>The result.</returns>
    public static double ZScoreForServiceLevel(double serviceLevelPct) => Quantile(Math.Clamp(serviceLevelPct, 0.01, 99.9999) / 100);

    private static double Tail(double q)
    {
        var numerator = (((((((((s_c[0] * q) + s_c[1]) * q) + s_c[2]) * q) + s_c[3]) * q) + s_c[4]) * q) + s_c[5];
        var denominator = (((((((s_d[0] * q) + s_d[1]) * q) + s_d[2]) * q) + s_d[3]) * q) + 1;
        return numerator / denominator;
    }
}
