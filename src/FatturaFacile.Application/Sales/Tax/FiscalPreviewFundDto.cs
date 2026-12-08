// <copyright file="FiscalPreviewFundDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The computed fund.
/// </summary>
/// <param name="Type">The type.</param>
/// <param name="Percent">The percentage.</param>
/// <param name="Base">The base.</param>
/// <param name="Amount">The amount.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="Nature">The natura.</param>
/// <param name="WithholdingApplies">Whether the fund is subject to withholding.</param>
public sealed record FiscalPreviewFundDto(
    string Type,
    [property: FixedScaleDecimal(2)] decimal Percent,
    [property: FixedScaleDecimal(2)] decimal Base,
    [property: FixedScaleDecimal(2)] decimal Amount,
    [property: FixedScaleDecimal(2)] decimal VatRate,
    [property: JsonPropertyName("natura")] string? Nature,
    bool WithholdingApplies);
