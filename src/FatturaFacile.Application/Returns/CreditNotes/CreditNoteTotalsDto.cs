// <copyright file="CreditNoteTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// The totals of the credit note of a return, after the restocking fee.
/// </summary>
/// <param name="Net">The taxable amount.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="Gross">The total.</param>
public sealed record CreditNoteTotalsDto(decimal Net, decimal Vat, decimal Gross);
