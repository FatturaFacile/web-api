// <copyright file="EsterometroTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The amounts in euro of the dashboard of the self-invoices.</summary>
/// <param name="TaxableEur">The taxable amount.</param>
/// <param name="VatEur">The VAT.</param>
/// <param name="DeductibleVatEur">The VAT that can be deducted.</param>
/// <param name="NonDeductibleVatEur">The VAT that cannot be deducted.</param>
public sealed record EsterometroTotalsDto(decimal TaxableEur, decimal VatEur, decimal DeductibleVatEur, decimal NonDeductibleVatEur);
