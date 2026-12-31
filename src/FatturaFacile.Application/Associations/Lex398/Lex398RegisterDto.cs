// <copyright file="Lex398RegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>The simplified register of a year.</summary>
/// <param name="Year">The year.</param>
/// <param name="Entries">The entries.</param>
/// <param name="ByRate">The totals by rate.</param>
/// <param name="Totals">The totals.</param>
public sealed record Lex398RegisterDto(
    int Year,
    IReadOnlyList<Lex398EntryDto> Entries,
    [property: JsonPropertyName("by_rate")] IReadOnlyList<Lex398RateDto> ByRate,
    Lex398TotalsDto Totals);
