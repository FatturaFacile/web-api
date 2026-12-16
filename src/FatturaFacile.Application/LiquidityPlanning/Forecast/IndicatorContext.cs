// <copyright file="IndicatorContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>What the crisis indicators need besides the flows and the projection.</summary>
/// <param name="OpeningCash">The cash on the first day.</param>
/// <param name="Start">The first day.</param>
/// <param name="HorizonDays">The length of the horizon.</param>
/// <param name="Settings">The settings.</param>
/// <param name="Position">The ledger figures.</param>
public sealed record IndicatorContext(decimal OpeningCash, DateOnly Start, int HorizonDays, LiquiditySettings Settings, LedgerPosition Position);
