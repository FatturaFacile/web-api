// <copyright file="ItalianVatVentilationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The part of the takings at one rate.
/// </summary>
/// <param name="Rate">The VAT rate.</param>
/// <param name="Nature">The nature, only at rate zero.</param>
/// <param name="Share">The share of the purchases, as a percentage.</param>
/// <param name="Gross">The part of the takings.</param>
/// <param name="Taxable">The taxable amount scorporated from the part.</param>
/// <param name="Vat">The VAT.</param>
public sealed record ItalianVatVentilationLine(
    [property: JsonPropertyName("rate"), FixedScaleDecimal(2)] decimal Rate,
    [property: JsonPropertyName("nature")] string? Nature,
    [property: JsonPropertyName("share"), FixedScaleDecimal(2)] decimal Share,
    [property: JsonPropertyName("gross"), FixedScaleDecimal(2)] decimal Gross,
    [property: JsonPropertyName("taxable"), FixedScaleDecimal(2)] decimal Taxable,
    [property: JsonPropertyName("vat"), FixedScaleDecimal(2)] decimal Vat);
