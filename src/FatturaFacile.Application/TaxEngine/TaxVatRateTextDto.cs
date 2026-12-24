// <copyright file="TaxVatRateTextDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The texts of a VAT code in one language.</summary>
/// <param name="Locale">The language.</param>
/// <param name="Name">The name.</param>
/// <param name="MandatoryInvoiceLegalWording">The invoice wording.</param>
public sealed record TaxVatRateTextDto(string Locale, string? Name, string? MandatoryInvoiceLegalWording);
