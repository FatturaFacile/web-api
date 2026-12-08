// <copyright file="TaxWithholdingTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The totals of the withholding report.
/// </summary>
/// <param name="GrossPaid">The compensation.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Withheld">The tax withheld.</param>
public sealed record TaxWithholdingTotalsDto(
    [property: FixedScaleDecimal(2)] decimal GrossPaid,
    [property: FixedScaleDecimal(2)] decimal Taxable,
    [property: FixedScaleDecimal(2)] decimal Withheld);
