// <copyright file="Lex398TotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>The totals of a register.</summary>
/// <param name="Taxable">The taxable total.</param>
/// <param name="Vat">The VAT total.</param>
/// <param name="FlatDeductionPercent">The flat-rate deduction share of the year, when configured.</param>
/// <param name="FlatDeduction">The deduction.</param>
/// <param name="VatDue">The VAT due.</param>
public sealed record Lex398TotalsDto(decimal Taxable, decimal Vat, decimal? FlatDeductionPercent, decimal? FlatDeduction, decimal? VatDue);
