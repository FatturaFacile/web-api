// <copyright file="CollectionAgingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>The open receivables by age, in the accounting currency.</summary>
/// <param name="AsOfDate">The day of the computation.</param>
/// <param name="CompanyId">The company filtered, or <see langword="null"/>.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalOpenReceivables">The open total.</param>
/// <param name="Buckets">The open amount by bucket.</param>
public sealed record CollectionAgingDto(
    [property: JsonPropertyName("as_of_date")] DateOnly AsOfDate,
    [property: JsonPropertyName("company_id")] Guid? CompanyId,
    [property: JsonPropertyName("currency")] string Currency,
    [property: JsonPropertyName("total_open_receivables")] decimal TotalOpenReceivables,
    [property: JsonPropertyName("buckets")] IReadOnlyDictionary<string, decimal> Buckets);
