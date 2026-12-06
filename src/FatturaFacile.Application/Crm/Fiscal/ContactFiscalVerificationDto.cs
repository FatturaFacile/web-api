// <copyright file="ContactFiscalVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// The outcome of the fiscal verification of a contact.
/// </summary>
/// <param name="ContactId">The verified contact.</param>
/// <param name="Lookup">The lookup outcome.</param>
/// <param name="FiscalVerifiedAt">When the contact was last verified; unchanged when the format is invalid.</param>
/// <param name="FiscalVerificationSource">The source of the last verification.</param>
public sealed record ContactFiscalVerificationDto(
    Guid ContactId,
    FiscalLookupResult Lookup,
    DateTime? FiscalVerifiedAt,
    string? FiscalVerificationSource);
