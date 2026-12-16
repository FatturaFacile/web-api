// <copyright file="LiquidationPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The quarter a liquidation covers.</summary>
/// <param name="Year">The fiscal year.</param>
/// <param name="Quarter">The quarter, 1 to 4.</param>
/// <param name="Start">The first day of the quarter.</param>
/// <param name="End">The last day of the quarter.</param>
public sealed record LiquidationPeriod(int Year, int Quarter, DateOnly Start, DateOnly End)
{
    /// <summary>Gets the days of the quarter.</summary>
    public int Days => End.DayNumber - Start.DayNumber + 1;
}
