// <copyright file="LiquidationTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The totals a liquidation stores.</summary>
/// <param name="Credit">The interest the pool owes.</param>
/// <param name="Debit">The interest the participants owe.</param>
/// <param name="Breaches">The number of rates outside the safe harbour.</param>
public sealed record LiquidationTotals(decimal Credit, decimal Debit, int Breaches);
