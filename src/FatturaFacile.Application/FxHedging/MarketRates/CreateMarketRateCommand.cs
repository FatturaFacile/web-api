// <copyright file="CreateMarketRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Stores a manual override of an FX spot or forward point of the company.</summary>
public sealed record CreateMarketRateCommand : ICommand<MarketRateDto>, ITransactionalRequest
{
    /// <summary>Gets the day the rate is quoted for.</summary>
    public Optional<DateOnly?> RateDate { get; init; }

    /// <summary>Gets the base currency.</summary>
    public Optional<string?> BaseCurrency { get; init; }

    /// <summary>Gets the quote currency.</summary>
    public Optional<string?> QuoteCurrency { get; init; }

    /// <summary>Gets the rate of one base unit in the quote currency.</summary>
    public Optional<decimal?> Rate { get; init; }

    /// <summary>Gets the tenor in days; zero or absent is the spot.</summary>
    public Optional<int?> TenorDays { get; init; }

    /// <summary>Gets the swap points; absent derives them from the spot.</summary>
    public Optional<decimal?> SwapPoints { get; init; }
}
