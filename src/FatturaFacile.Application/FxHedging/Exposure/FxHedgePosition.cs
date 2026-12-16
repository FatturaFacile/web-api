// <copyright file="FxHedgePosition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The signed position of an active hedge in a currency: positive is long the currency, negative short.</summary>
/// <param name="Currency">The currency.</param>
/// <param name="Date">The maturity day.</param>
/// <param name="Amount">The signed amount.</param>
public sealed record FxHedgePosition(string Currency, DateOnly Date, decimal Amount);
