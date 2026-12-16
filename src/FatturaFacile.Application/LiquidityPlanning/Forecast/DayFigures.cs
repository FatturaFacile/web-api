// <copyright file="DayFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The figures of one day of a projection, before they are written as text.</summary>
/// <param name="Date">The day.</param>
/// <param name="Inflows">The inflows.</param>
/// <param name="Outflows">The outflows.</param>
/// <param name="Net">The net flow.</param>
/// <param name="Closing">The closing balance.</param>
/// <param name="Tiers">The inflows and outflows by reliability tier.</param>
public sealed record DayFigures(DateOnly Date, decimal Inflows, decimal Outflows, decimal Net, decimal Closing, IReadOnlyDictionary<string, TierFigures> Tiers);
