// <copyright file="ExchangeRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>A stored exchange rate (Laravel "ExchangeRateResource").</summary>
/// <param name="Id">The rate.</param>
/// <param name="Base">The source currency.</param>
/// <param name="Quote">The target currency.</param>
/// <param name="Rate">The rate with six decimals.</param>
/// <param name="RateType">The kind.</param>
/// <param name="Source">Where it comes from.</param>
/// <param name="ValidOn">The day.</param>
/// <param name="IsDerived">Whether it was derived.</param>
/// <param name="IsContract">Whether it is a contract rate.</param>
/// <param name="Version">The version.</param>
/// <param name="SupersededBy">The newer version.</param>
/// <param name="TenantId">The owner.</param>
/// <param name="Reason">The reason.</param>
/// <param name="ContractReference">The contract.</param>
/// <param name="CreatedAt">When it was recorded.</param>
public sealed record ExchangeRateDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("base")] string Base,
    [property: JsonPropertyName("quote")] string Quote,
    [property: JsonPropertyName("rate")] string Rate,
    [property: JsonPropertyName("rate_type")] string RateType,
    [property: JsonPropertyName("source")] string Source,
    [property: JsonPropertyName("valid_on")] DateOnly ValidOn,
    [property: JsonPropertyName("is_derived")] bool IsDerived,
    [property: JsonPropertyName("is_contract")] bool IsContract,
    [property: JsonPropertyName("version")] int Version,
    [property: JsonPropertyName("superseded_by")] Guid? SupersededBy,
    [property: JsonPropertyName("tenant_id")] Guid? TenantId,
    [property: JsonPropertyName("reason")] string? Reason,
    [property: JsonPropertyName("contract_reference")] string? ContractReference,
    [property: JsonPropertyName("created_at")] DateTime? CreatedAt);
