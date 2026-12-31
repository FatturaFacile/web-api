// <copyright file="ReceivablesAgingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The aging of the receivables (Laravel "ReceivableAgingService::aging").
/// </summary>
/// <param name="AsOf">The day of the report.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="AvailableCurrencies">The currencies of the open items.</param>
/// <param name="Buckets">The buckets.</param>
/// <param name="Totals">The open amount by bucket.</param>
/// <param name="TotalOpen">The total open amount.</param>
/// <param name="TotalOverdue">The overdue amount.</param>
/// <param name="Over90">The amount more than 90 days overdue.</param>
/// <param name="Customers">The customers, the most overdue first.</param>
public sealed record ReceivablesAgingDto(
    DateOnly AsOf,
    string Currency,
    IReadOnlyList<string> AvailableCurrencies,
    IReadOnlyList<AgingBucketDto> Buckets,
    IReadOnlyDictionary<string, string> Totals,
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal TotalOverdue,
    [property: FixedScaleDecimal(2), JsonPropertyName("over_90")] decimal Over90,
    IReadOnlyList<AgingCustomerDto> Customers);
