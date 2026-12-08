// <copyright file="ItalianVatPrintTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The totals and the content hash of a definitive print.
/// </summary>
/// <param name="TotalTaxable">The taxable total.</param>
/// <param name="TotalVat">The VAT total.</param>
/// <param name="TotalDeductibleVat">The deductible VAT total.</param>
/// <param name="ContentHash">The SHA-256 of the printed lines.</param>
public sealed record ItalianVatPrintTotals(decimal TotalTaxable, decimal TotalVat, decimal TotalDeductibleVat, string ContentHash);
