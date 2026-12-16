// <copyright file="TierFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The inflows and outflows of one reliability tier.</summary>
/// <param name="Inflows">The inflows.</param>
/// <param name="Outflows">The outflows.</param>
public readonly record struct TierFigures(decimal Inflows, decimal Outflows)
{
    /// <summary>Adds two figures.</summary>
    /// <param name="other">The figures to add.</param>
    /// <returns>The sum.</returns>
    public TierFigures Plus(TierFigures other) => new(Inflows + other.Inflows, Outflows + other.Outflows);
}
