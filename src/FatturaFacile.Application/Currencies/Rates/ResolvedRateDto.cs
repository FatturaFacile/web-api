// <copyright file="ResolvedRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>The rate that applies on a day.</summary>
/// <param name="Base">The source currency.</param>
/// <param name="Quote">The target currency.</param>
/// <param name="Rate">The rate with six decimals.</param>
/// <param name="RateType">The kind.</param>
/// <param name="Source">Where it comes from.</param>
/// <param name="ValidOn">The day of the rate used.</param>
/// <param name="RequestedDate">The day asked.</param>
/// <param name="IsDerived">Whether it is inverse or crossed.</param>
/// <param name="IsContract">Whether it is a contract rate.</param>
/// <param name="IsFallbackDate">Whether an earlier day was used.</param>
/// <param name="RateId">The stored rate, null when crossed or identity.</param>
public sealed record ResolvedRateDto(
    [property: JsonPropertyName("base")] string Base,
    [property: JsonPropertyName("quote")] string Quote,
    [property: JsonPropertyName("rate")] string Rate,
    [property: JsonPropertyName("rate_type")] string RateType,
    [property: JsonPropertyName("source")] string Source,
    [property: JsonPropertyName("valid_on")] DateOnly ValidOn,
    [property: JsonPropertyName("requested_date")] DateOnly RequestedDate,
    [property: JsonPropertyName("is_derived")] bool IsDerived,
    [property: JsonPropertyName("is_contract")] bool IsContract,
    [property: JsonPropertyName("is_fallback_date")] bool IsFallbackDate,
    [property: JsonPropertyName("rate_id")] Guid? RateId);
