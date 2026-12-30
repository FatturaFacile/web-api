// <copyright file="PartnerSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>The fields of a partner the MDM screens show.</summary>
/// <param name="Id">The partner.</param>
/// <param name="Type">The relationship type.</param>
/// <param name="DisplayName">The name shown.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="Country">The country.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="UidNumber">The Swiss UID.</param>
/// <param name="FiscalCode">The tax code.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="RegistryLastVerifiedAt">The last registry check.</param>
public sealed record PartnerSummaryDto(
    Guid Id,
    string Type,
    string DisplayName,
    string? CompanyName,
    string? FirstName,
    string? LastName,
    string Country,
    string? VatNumber,
    string? UidNumber,
    string? FiscalCode,
    string? Email,
    string? Phone,
    DateTime? RegistryLastVerifiedAt);
