// <copyright file="ListRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Lists the rates in force, the latest day first.</summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListRatesQuery(GridRequest Grid) : IQuery<GridResult<ExchangeRateDto>>
{
    /// <summary>Gets the source currency.</summary>
    public string? Base { get; init; }

    /// <summary>Gets the target currency.</summary>
    public string? Quote { get; init; }

    /// <summary>Gets the kind.</summary>
    public string? RateType { get; init; }

    /// <summary>Gets the first day, Y-m-d.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last day, Y-m-d.</summary>
    public string? To { get; init; }
}
