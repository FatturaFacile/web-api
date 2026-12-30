// <copyright file="AgingReportTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The totals of the aging report in one currency.
/// </summary>
/// <param name="Currency">The currency.</param>
/// <param name="Current">Not yet due.</param>
/// <param name="Days1To30">Up to 30 days overdue.</param>
/// <param name="Days31To60">31 to 60 days overdue.</param>
/// <param name="Days61To90">61 to 90 days overdue.</param>
/// <param name="Over90">More than 90 days overdue.</param>
/// <param name="TotalOpen">The total open amount.</param>
public sealed record AgingReportTotalDto(
    string Currency,
    [property: FixedScaleDecimal(2)] decimal Current,
    [property: FixedScaleDecimal(2), JsonPropertyName("days_1_30")] decimal Days1To30,
    [property: FixedScaleDecimal(2), JsonPropertyName("days_31_60")] decimal Days31To60,
    [property: FixedScaleDecimal(2), JsonPropertyName("days_61_90")] decimal Days61To90,
    [property: FixedScaleDecimal(2), JsonPropertyName("over_90")] decimal Over90,
    [property: FixedScaleDecimal(2)] decimal TotalOpen);
