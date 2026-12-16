// <copyright file="FxForwardQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>The spot and the forward rate of a maturity.</summary>
/// <param name="Spot">The spot rate of the day.</param>
/// <param name="Forward">The forward rate of the maturity.</param>
/// <param name="Observable">Whether the forward comes from stored market points (or a manual override), not from the interest rate parity.</param>
public sealed record FxForwardQuote(decimal Spot, decimal Forward, bool Observable);
