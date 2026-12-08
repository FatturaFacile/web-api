// <copyright file="StampDutyReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The quarterly stamp duty report.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="Count">The number of invoices.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="F24">The payment data.</param>
/// <param name="Invoices">The invoices.</param>
public sealed record StampDutyReportDto(
    int Year,
    int Quarter,
    int Count,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    [property: JsonPropertyName("f24")] StampDutyF24Dto F24,
    IReadOnlyList<StampDutyInvoiceDto> Invoices);
