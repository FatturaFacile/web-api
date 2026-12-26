// <copyright file="NormalDistribution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>Standard normal quantiles (Acklam's rational approximation, relative error below 1.2e-9).</summary>
public static class NormalDistribution
{
    /// <summary>The magnitude of the z-score of the 10th and 90th percentiles.</summary>
    public const double Z80 = 1.2815515655446004;

    /// <summary>The z-score the inventory formulas use for a 95% service level.</summary>
    public const double Z95 = 1.65;

    private const double Low = 0.02425;

    private static readonly double[] CentralNumerator = [-3.969683028665376e+01, 2.209460984245205e+02, -2.759285104469687e+02, 1.383577518672690e+02, -3.066479806614716e+01, 2.506628277459239e+00];
    private static readonly double[] CentralDenominator = [-5.447609879822406e+01, 1.615858368580409e+02, -1.556989798598866e+02, 6.680131188771972e+01, -1.328068155288572e+01];
    private static readonly double[] TailNumerator = [-7.784894002430293e-03, -3.223964580411365e-01, -2.400758277161838e+00, -2.549732539343734e+00, 4.374664141464968e+00, 2.938163982698783e+00];
    private static readonly double[] TailDenominator = [7.784695709041462e-03, 3.224671290700398e-01, 2.445134137142996e+00, 3.754408661907416e+00];

    /// <summary>Gets the quantile of a probability.</summary>
    /// <param name="p">The probability, strictly between 0 and 1.</param>
    /// <returns>The z-score.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static double Quantile(double p)
    {
        if (p is <= 0d or >= 1d)
        {
            throw new ArgumentOutOfRangeException(nameof(p), "The probability must be strictly between 0 and 1.");
        }

        if (p < Low)
        {
            return Tail(Math.Sqrt(-2d * Math.Log(p)));
        }

        if (p > 1d - Low)
        {
            return -Tail(Math.Sqrt(-2d * Math.Log(1d - p)));
        }

        var q = p - 0.5;
        var r = q * q;
        return Horner(CentralNumerator, r) * q / ((Horner(CentralDenominator, r) * r) + 1d);
    }

    private static double Horner(double[] coefficients, double x) => coefficients.Aggregate((sum, next) => (sum * x) + next);

    private static double Tail(double q) => Horner(TailNumerator, q) / ((Horner(TailDenominator, q) * q) + 1d);
}
