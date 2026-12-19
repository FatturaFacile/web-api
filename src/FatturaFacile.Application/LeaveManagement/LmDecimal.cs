// <copyright file="LmDecimal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Decimal arithmetic of the leave balances: products and quotients are cut at eight digits, results are rounded to two.</summary>
public static class LmDecimal
{
    private const decimal Unit = 100_000_000m;

    /// <summary>Multiplies two numbers, cutting the result at eight digits.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>The product.</returns>
    public static decimal Mul(decimal left, decimal right) => Cut(left * right);

    /// <summary>Divides two numbers, cutting the result at eight digits.</summary>
    /// <param name="left">The dividend.</param>
    /// <param name="right">The divisor, not zero.</param>
    /// <returns>The quotient.</returns>
    public static decimal Div(decimal left, decimal right) => Cut(left / right);

    /// <summary>Rounds to two digits, half away from zero.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The rounded number.</returns>
    public static decimal Round2(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal Cut(decimal value) => decimal.Truncate(value * Unit) / Unit;
}
