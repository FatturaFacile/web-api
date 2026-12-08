// <copyright file="FiscalPreviewLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// One computed line.
/// </summary>
/// <param name="Net">The net amount.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="Nature">The natura.</param>
public sealed record FiscalPreviewLineDto(
    [property: FixedScaleDecimal(2)] decimal Net,
    [property: FixedScaleDecimal(2)] decimal TaxRate,
    [property: JsonPropertyName("natura")] string? Nature);
