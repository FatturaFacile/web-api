// <copyright file="InvoiceContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The customer of an invoice as the invoice resource shows it.
/// </summary>
/// <param name="Id">The contact identifier.</param>
/// <param name="Name">The company name, else the full name of the person.</param>
/// <param name="Country">The country of the contact.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="UidNumber">The Swiss UID number.</param>
/// <param name="SdiCode">The recipient code of the Italian exchange system.</param>
/// <param name="Pec">The certified e-mail address.</param>
public sealed record InvoiceContactDto(
    Guid Id,
    string Name,
    string Country,
    string? VatNumber,
    string? FiscalCode,
    string? UidNumber,
    string? SdiCode,
    string? Pec);
