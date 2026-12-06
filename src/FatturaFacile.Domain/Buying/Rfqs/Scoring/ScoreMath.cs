// <copyright file="ScoreMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs.Scoring;

/// <summary>
/// Fixed-scale decimal arithmetic of the scoring (the "bcmath" steps of the Laravel scoring service).
/// </summary>
internal static class ScoreMath
{
    /// <summary>
    /// Rounds half away from zero.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="scale">The decimals to keep.</param>
    /// <returns>The rounded value.</returns>
    internal static decimal Round(decimal value, int scale) => decimal.Round(value, scale, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Multiplies and rounds.
    /// </summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <param name="scale">The decimals to keep.</param>
    /// <returns>The product.</returns>
    internal static decimal Mul(decimal left, decimal right, int scale) => Round(left * right, scale);

    /// <summary>
    /// Divides and rounds; dividing by zero gives zero.
    /// </summary>
    /// <param name="dividend">The dividend.</param>
    /// <param name="divisor">The divisor.</param>
    /// <param name="scale">The decimals to keep.</param>
    /// <returns>The quotient.</returns>
    internal static decimal Div(decimal dividend, decimal divisor, int scale) => divisor == 0m ? 0m : Round(dividend / divisor, scale);

    /// <summary>
    /// Caps a score at 100.
    /// </summary>
    /// <param name="score">The score.</param>
    /// <returns>The score, at most 100.</returns>
    internal static decimal Cap(decimal score) => Math.Min(score, 100m);
}
