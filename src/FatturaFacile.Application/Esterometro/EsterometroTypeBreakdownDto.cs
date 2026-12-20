// <copyright file="EsterometroTypeBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The self-invoices of a document type on the dashboard.</summary>
/// <param name="DocumentType">The document type.</param>
/// <param name="Label">The description of the type.</param>
/// <param name="Count">The self-invoices of the type.</param>
/// <param name="TaxableEur">Their taxable amount.</param>
/// <param name="VatEur">Their VAT.</param>
/// <param name="OverdueCount">Those past the deadline.</param>
public sealed record EsterometroTypeBreakdownDto(string DocumentType, string Label, int Count, decimal TaxableEur, decimal VatEur, int OverdueCount);
