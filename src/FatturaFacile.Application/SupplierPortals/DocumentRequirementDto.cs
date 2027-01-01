// <copyright file="DocumentRequirementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A document requirement.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Country">The country.</param>
/// <param name="IsMandatory">Whether mandatory.</param>
/// <param name="RequiresExpiry">Whether it expires.</param>
/// <param name="ValidityDays">The validity.</param>
/// <param name="AlertDays">The alert lead.</param>
/// <param name="IsActive">Whether active.</param>
/// <param name="SortOrder">The position.</param>
/// <param name="Criticality">The criticality.</param>
/// <param name="SupplierCategoryId">The category.</param>
/// <param name="LegalReference">The legal reference.</param>
/// <param name="IssuingAuthority">The authority.</param>
public sealed record DocumentRequirementDto(Guid Id, string Code, string Name, string? Country, bool IsMandatory, bool RequiresExpiry, int? ValidityDays, int AlertDays, bool IsActive, int SortOrder, string Criticality, Guid? SupplierCategoryId, string? LegalReference, string? IssuingAuthority)
{
    /// <summary>Gets the newest submission, on an onboarding checklist.</summary>
    public DocumentSubmissionDto? Submission { get; init; }
}
