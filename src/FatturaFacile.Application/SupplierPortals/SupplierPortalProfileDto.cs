// <copyright file="SupplierPortalProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What a supplier sees about itself.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CompanyName">The name.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="QualificationStatus">The qualification.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Pec">The certified email.</param>
/// <param name="SdiCode">The SDI code.</param>
/// <param name="OnboardingStatus">The onboarding status.</param>
/// <param name="StatusReason">The reason of the status.</param>
/// <param name="CanEdit">Whether input is accepted.</param>
/// <param name="Requirements">The requirements.</param>
/// <param name="Documents">The submitted documents.</param>
public sealed record SupplierPortalProfileDto(Guid SupplierId, string CompanyName, string? VatNumber, string QualificationStatus, string? Email, string? Phone, string? Pec, string? SdiCode, string? OnboardingStatus, string? StatusReason, bool CanEdit, IReadOnlyList<DocumentRequirementDto> Requirements, IReadOnlyList<DocumentSubmissionDto> Documents)
{
    /// <summary>Gets the fiscal code.</summary>
    public string? FiscalCode { get; init; }

    /// <summary>Gets the country of the onboarding.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the masked IBAN of the contact.</summary>
    public string? IbanMasked { get; init; }
}
