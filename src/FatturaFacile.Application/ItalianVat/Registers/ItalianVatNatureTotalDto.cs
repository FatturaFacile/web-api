// <copyright file="ItalianVatNatureTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// The totals of one nature of the operations without VAT.
/// </summary>
/// <param name="Nature">The nature.</param>
/// <param name="Count">The number of lines.</param>
/// <param name="Taxable">The taxable total.</param>
/// <param name="Vat">The VAT total.</param>
/// <param name="DeductibleVat">The deductible VAT.</param>
/// <param name="NonDeductibleVat">The non-deductible VAT.</param>
public sealed record ItalianVatNatureTotalDto(
    string Nature,
    int Count,
    [property: FixedScaleDecimal(2)] decimal Taxable,
    [property: FixedScaleDecimal(2)] decimal Vat,
    [property: FixedScaleDecimal(2)] decimal DeductibleVat,
    [property: FixedScaleDecimal(2)] decimal NonDeductibleVat);
