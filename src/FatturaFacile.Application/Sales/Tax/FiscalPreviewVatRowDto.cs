// <copyright file="FiscalPreviewVatRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// One row of the VAT summary.
/// </summary>
/// <param name="Rate">The rate.</param>
/// <param name="Nature">The natura.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Tax">The tax.</param>
/// <param name="Payability">The payability.</param>
public sealed record FiscalPreviewVatRowDto(
    [property: FixedScaleDecimal(2)] decimal Rate,
    [property: JsonPropertyName("natura")] string? Nature,
    [property: FixedScaleDecimal(2)] decimal Taxable,
    [property: FixedScaleDecimal(2)] decimal Tax,
    string? Payability);
