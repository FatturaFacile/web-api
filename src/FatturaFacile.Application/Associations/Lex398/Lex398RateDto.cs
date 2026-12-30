// <copyright file="Lex398RateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>The totals of one VAT rate.</summary>
/// <param name="VatRate">The rate; null when none.</param>
/// <param name="Taxable">The taxable total.</param>
/// <param name="Vat">The VAT total.</param>
public sealed record Lex398RateDto(decimal? VatRate, decimal Taxable, decimal Vat);
