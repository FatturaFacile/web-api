// <copyright file="ItalianVatCuSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// The withholding agent as written in the telematic file and printed on the certification.
/// </summary>
/// <param name="TaxCode">The codice fiscale (or VAT number) without country prefix.</param>
/// <param name="VatNumber">The VAT number as stored.</param>
/// <param name="Denomination">The legal name.</param>
/// <param name="Street">The street.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Province">The province.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Email">The e-mail.</param>
public sealed record ItalianVatCuSender(
    string TaxCode,
    string VatNumber,
    string Denomination,
    string Street,
    string PostalCode,
    string City,
    string Province,
    string Phone,
    string Email);
