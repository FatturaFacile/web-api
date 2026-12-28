// <copyright file="DssFxDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The rates between the two reporting currencies.</summary>
/// <param name="ChfEur">Francs to euros.</param>
/// <param name="EurChf">Euros to francs.</param>
/// <param name="AsOf">The day of the rates.</param>
public sealed record DssFxDto(
    [property: JsonPropertyName("CHF_EUR")] decimal? ChfEur,
    [property: JsonPropertyName("EUR_CHF")] decimal? EurChf,
    DateOnly AsOf);
