// <copyright file="ImportedContact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>The values of one imported contact row.</summary>
/// <param name="Type">The relationship type.</param>
/// <param name="Country">The country.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Phone">The phone number.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="Pec">The certified e-mail address.</param>
/// <param name="SdiCode">The SDI code.</param>
public sealed record ImportedContact(
    string Type,
    string Country,
    string? CompanyName,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Phone,
    string? VatNumber,
    string? FiscalCode,
    string? Pec,
    string? SdiCode);
