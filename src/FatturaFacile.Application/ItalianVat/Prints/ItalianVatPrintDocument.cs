// <copyright file="ItalianVatPrintDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// What the PDF of a definitive print shows (Laravel view "italian-vat::register-print"): every page carries the company, the
/// sectional, the page number, the stamp reference and the content hash.
/// </summary>
/// <param name="CompanyName">The legal name of the company.</param>
/// <param name="VatNumber">The VAT number of the company.</param>
/// <param name="Section">The sectional.</param>
/// <param name="Print">The print; the first page number is its "PageFrom".</param>
/// <param name="Pages">The lines of each page.</param>
public sealed record ItalianVatPrintDocument(
    string CompanyName,
    string? VatNumber,
    ItalianVatSection Section,
    ItalianVatRegisterPrint Print,
    IReadOnlyList<IReadOnlyList<ItalianVatPrintLine>> Pages);
