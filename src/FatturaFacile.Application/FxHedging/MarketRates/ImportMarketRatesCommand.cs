// <copyright file="ImportMarketRatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Imports the daily fixing of the ECB (foreign currencies per EUR) or of the SNB (CHF per foreign currency).</summary>
public sealed record ImportMarketRatesCommand : ICommand<IReadOnlyList<MarketRateDto>>, ITransactionalRequest
{
    /// <summary>Gets the source, "ecb" or "snb".</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the day of the fixing.</summary>
    public Optional<DateOnly?> RateDate { get; init; }

    /// <summary>Gets the quotes, by currency.</summary>
    public Optional<IReadOnlyDictionary<string, decimal>?> Quotes { get; init; }
}
