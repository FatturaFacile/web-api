// <copyright file="FiscalClosureKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The figures of the selected closures.</summary>
/// <param name="TotalCash">The cash.</param>
/// <param name="TotalElectronic">The electronic takings.</param>
/// <param name="TotalAmount">The total.</param>
/// <param name="TotalVat">The VAT.</param>
/// <param name="PendingTransmissions">The closures the tax authority has not accepted yet.</param>
public sealed record FiscalClosureKpisDto(
    [property: JsonPropertyName("total_cash")] decimal TotalCash,
    [property: JsonPropertyName("total_electronic")] decimal TotalElectronic,
    [property: JsonPropertyName("total_amount")] decimal TotalAmount,
    [property: JsonPropertyName("total_vat")] decimal TotalVat,
    [property: JsonPropertyName("pending_transmissions")] int PendingTransmissions);
