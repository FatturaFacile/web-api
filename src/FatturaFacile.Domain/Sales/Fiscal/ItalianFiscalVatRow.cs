// <copyright file="ItalianFiscalVatRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// One row of the VAT summary, per rate and natura.
/// </summary>
/// <param name="Rate">The rate.</param>
/// <param name="Nature">The natura.</param>
/// <param name="Taxable">The taxable amount.</param>
/// <param name="Tax">The tax.</param>
/// <param name="Payability">The payability of a row with VAT.</param>
public sealed record ItalianFiscalVatRow(decimal Rate, string? Nature, decimal Taxable, decimal Tax, string? Payability);
