// <copyright file="CreateQuickPosCustomerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Creates a customer at the counter, or returns the one with the same VAT number, tax code or UID.</summary>
/// <param name="CompanyName">The company name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The tax code.</param>
/// <param name="SdiCode">The SDI code.</param>
/// <param name="Pec">The certified e-mail.</param>
/// <param name="UidNumber">The Swiss UID.</param>
/// <param name="Email">The e-mail.</param>
/// <param name="Country">The ISO country, "IT" when omitted.</param>
/// <param name="Address">The billing address.</param>
public sealed record CreateQuickPosCustomerCommand(
    string? CompanyName,
    string? FirstName,
    string? LastName,
    string? VatNumber,
    string? FiscalCode,
    string? SdiCode,
    string? Pec,
    string? UidNumber,
    string? Email,
    string? Country,
    PosAddressInput? Address) : IRequest<PosCustomerDto>;
