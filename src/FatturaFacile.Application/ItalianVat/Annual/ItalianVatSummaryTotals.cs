// <copyright file="ItalianVatSummaryTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The totals of a register in the year.
/// </summary>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="DeductibleVat">The deductible VAT.</param>
public sealed record ItalianVatSummaryTotals(string Taxable, string Vat, string DeductibleVat);
