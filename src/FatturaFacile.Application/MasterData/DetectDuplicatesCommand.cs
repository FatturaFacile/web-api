// <copyright file="DetectDuplicatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Finds the stored partners a record about to be saved would duplicate.</summary>
/// <param name="CompanyName">The company name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="UidNumber">The UID.</param>
/// <param name="FiscalCode">The tax code.</param>
/// <param name="Iban">The bank account.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Type">The partner type.</param>
/// <param name="Country">The country.</param>
/// <param name="ExcludePartnerId">The partner being edited.</param>
/// <param name="Persist">Whether the findings are queued for review.</param>
public sealed record DetectDuplicatesCommand(
    string? CompanyName = null,
    string? FirstName = null,
    string? LastName = null,
    string? VatNumber = null,
    string? UidNumber = null,
    string? FiscalCode = null,
    string? Iban = null,
    string? Email = null,
    string? Phone = null,
    string? Type = null,
    string? Country = null,
    Guid? ExcludePartnerId = null,
    bool? Persist = null) : IRequest<IReadOnlyList<DuplicateMatchDto>>;
