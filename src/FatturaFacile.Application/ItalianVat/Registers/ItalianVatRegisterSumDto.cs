// <copyright file="ItalianVatRegisterSumDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// The totals of a register view.
/// </summary>
/// <param name="Taxable">The taxable total.</param>
/// <param name="Vat">The VAT total.</param>
/// <param name="DeductibleVat">The deductible VAT.</param>
/// <param name="NonDeductibleVat">The non-deductible VAT.</param>
/// <param name="Gross">The gross total.</param>
public sealed record ItalianVatRegisterSumDto(
    [property: FixedScaleDecimal(2)] decimal Taxable,
    [property: FixedScaleDecimal(2)] decimal Vat,
    [property: FixedScaleDecimal(2)] decimal DeductibleVat,
    [property: FixedScaleDecimal(2)] decimal NonDeductibleVat,
    [property: FixedScaleDecimal(2)] decimal Gross);
