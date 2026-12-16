// <copyright file="FxDerivativeTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pricing;

/// <summary>
/// The contractual terms of an FX derivative the pricer needs (Laravel "DerivativeTerms"). Rates are quoted as units of the sell currency for one
/// unit of the buy currency; the notional is in the buy currency. For a swap the value date is the near leg and the maturity date the far leg
/// (the strike is the far rate).
/// </summary>
/// <param name="Instrument">The instrument, one of the instrument types.</param>
/// <param name="Notional">The notional in the buy currency.</param>
/// <param name="Strike">The contract rate.</param>
/// <param name="SpotAtInception">The spot rate at inception.</param>
/// <param name="SwapPoints">The swap points.</param>
/// <param name="OptionCap">The cap of a collar.</param>
/// <param name="OptionFloor">The floor of a collar.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="MaturityDate">The maturity date.</param>
public sealed record FxDerivativeTerms(
    string Instrument,
    decimal Notional,
    decimal Strike,
    decimal? SpotAtInception,
    decimal SwapPoints,
    decimal? OptionCap,
    decimal? OptionFloor,
    DateOnly ValueDate,
    DateOnly MaturityDate);
