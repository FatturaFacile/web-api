// <copyright file="FiscalPreviewWithholdingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The computed withholding.
/// </summary>
/// <param name="Type">The type.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Rate">The rate.</param>
/// <param name="TaxablePercent">The taxable percentage.</param>
/// <param name="IncludesFund">Whether the base includes the fund.</param>
/// <param name="Base">The base.</param>
/// <param name="Amount">The amount.</param>
public sealed record FiscalPreviewWithholdingDto(
    string Type,
    string Reason,
    [property: FixedScaleDecimal(2)] decimal Rate,
    [property: FixedScaleDecimal(2)] decimal TaxablePercent,
    bool IncludesFund,
    [property: FixedScaleDecimal(2)] decimal Base,
    [property: FixedScaleDecimal(2)] decimal Amount);
