// <copyright file="MarketRateFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>The filters of the list of market rates; like in Laravel an empty or unreadable one is ignored.</summary>
public sealed record MarketRateFilters
{
    /// <summary>Gets the base currency.</summary>
    public string? BaseCurrency { get; init; }

    /// <summary>Gets the quote currency.</summary>
    public string? QuoteCurrency { get; init; }

    /// <summary>Gets the source.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the day: the rates quoted on it or before.</summary>
    public string? Date { get; init; }

    /// <summary>Gets the tenor in days.</summary>
    public string? TenorDays { get; init; }
}
