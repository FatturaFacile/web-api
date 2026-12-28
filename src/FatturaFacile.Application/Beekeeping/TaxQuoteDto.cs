// <copyright file="TaxQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The VAT of a sale of apiculture products.
/// </summary>
/// <param name="Country">The country.</param>
/// <param name="Regime">The VAT regime.</param>
/// <param name="Kind">The product kind.</param>
/// <param name="Channel">The sale channel.</param>
/// <param name="Rate">The VAT rate in percent.</param>
/// <param name="Net">The net amount.</param>
/// <param name="Vat">The VAT amount.</param>
/// <param name="Gross">The gross amount.</param>
/// <param name="InputVatDeductible">Whether input VAT is deductible.</param>
/// <param name="Notes">The note keys explaining the rate.</param>
public sealed record TaxQuoteDto(
    string Country,
    string Regime,
    string Kind,
    string Channel,
    decimal Rate,
    decimal Net,
    decimal Vat,
    decimal Gross,
    bool InputVatDeductible,
    IReadOnlyList<string> Notes);
