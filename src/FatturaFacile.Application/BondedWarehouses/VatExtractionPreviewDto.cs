// <copyright file="VatExtractionPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// What an extraction would record.
/// </summary>
/// <param name="TotalTaxableExtractionBase">The taxable base.</param>
/// <param name="VatRatePercent">The VAT rate.</param>
/// <param name="VatAmount">The VAT.</param>
/// <param name="TotalWithVat">The base plus the VAT.</param>
/// <param name="SdiDocumentType">The SdI document type.</param>
/// <param name="AvailableQuantity">The quantity held according to the register.</param>
/// <param name="SufficientStock">Whether the quantity asked is held.</param>
/// <param name="RequiresF24">Whether an F24 payment is needed.</param>
public sealed record VatExtractionPreviewDto(
    [property: FixedScaleDecimal(2)] decimal TotalTaxableExtractionBase,
    decimal VatRatePercent,
    [property: FixedScaleDecimal(2)] decimal VatAmount,
    [property: FixedScaleDecimal(2)] decimal TotalWithVat,
    string SdiDocumentType,
    decimal AvailableQuantity,
    bool SufficientStock,
    bool RequiresF24);
