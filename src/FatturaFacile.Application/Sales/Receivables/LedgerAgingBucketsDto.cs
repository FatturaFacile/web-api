// <copyright file="LedgerAgingBucketsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The amounts of the sub-ledger by age.
/// </summary>
/// <param name="Current">Not yet due.</param>
/// <param name="Days1To30">Up to 30 days overdue.</param>
/// <param name="Days31To60">31 to 60 days overdue.</param>
/// <param name="Days61To90">61 to 90 days overdue.</param>
/// <param name="Days90Plus">More than 90 days overdue.</param>
/// <param name="TotalOverdue">The overdue total.</param>
/// <param name="TotalOutstanding">The outstanding total.</param>
public sealed record LedgerAgingBucketsDto(
    decimal Current,
    [property: JsonPropertyName("days_1_30")] decimal Days1To30,
    [property: JsonPropertyName("days_31_60")] decimal Days31To60,
    [property: JsonPropertyName("days_61_90")] decimal Days61To90,
    [property: JsonPropertyName("days_90_plus")] decimal Days90Plus,
    decimal TotalOverdue,
    decimal TotalOutstanding);
