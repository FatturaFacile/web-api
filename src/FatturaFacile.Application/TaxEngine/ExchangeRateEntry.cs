// <copyright file="ExchangeRateEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A rate to store.</summary>
public sealed record ExchangeRateEntry
{
    /// <summary>Gets the day of publication.</summary>
    public DateOnly? RateDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the units of the currency for one euro.</summary>
    public decimal? RatePerEur { get; init; }
}
