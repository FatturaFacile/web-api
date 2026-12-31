// <copyright file="PublicClientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>A customer as the public API lists it.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Type">The type.</param>
/// <param name="Name">The company name, else first and last name.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="Email">The e-mail.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Country">The country.</param>
/// <param name="SdiCode">The SDI code.</param>
/// <param name="Pec">The certified e-mail.</param>
/// <param name="PaymentTermsDays">The payment terms in days.</param>
public sealed record PublicClientDto(
    Guid Id,
    string Type,
    string Name,
    string? VatNumber,
    string? FiscalCode,
    string? Email,
    string? Phone,
    string Country,
    string? SdiCode,
    string? Pec,
    int PaymentTermsDays);
