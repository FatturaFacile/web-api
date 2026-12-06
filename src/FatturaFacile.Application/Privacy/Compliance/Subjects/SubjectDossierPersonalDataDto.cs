// <copyright file="SubjectDossierPersonalDataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// The personal data of the exported contact.
/// </summary>
/// <param name="CompanyName">The company name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Phone">The phone number.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="UidNumber">The UID number.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="Addresses">The addresses.</param>
public sealed record SubjectDossierPersonalDataDto(
    string? CompanyName,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Phone,
    string? VatNumber,
    string? FiscalCode,
    string? UidNumber,
    string? Iban,
    IReadOnlyList<SubjectDossierAddressDto> Addresses);
