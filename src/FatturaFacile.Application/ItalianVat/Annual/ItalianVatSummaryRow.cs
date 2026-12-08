// <copyright file="ItalianVatSummaryRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The totals of a register for one rate and nature.
/// </summary>
/// <param name="Rate">The VAT rate.</param>
/// <param name="Nature">The nature of the operations without VAT.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="DeductibleVat">The deductible VAT.</param>
public sealed record ItalianVatSummaryRow(string Rate, string? Nature, string Taxable, string Vat, string DeductibleVat);
