// <copyright file="SupplierOnboardingDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An onboarding with its checklist.</summary>
/// <param name="Onboarding">The onboarding.</param>
/// <param name="Requirements">The required documents with their newest submission.</param>
/// <param name="Blockers">What keeps it from being approved.</param>
public sealed record SupplierOnboardingDetailDto(
    SupplierPortalOnboardingDto Onboarding,
    IReadOnlyList<DocumentRequirementDto> Requirements,
    IReadOnlyList<SupplierOnboardingBlockerDto> Blockers)
{
    /// <summary>Gets the newest completed qualification assessment.</summary>
    public QualificationAssessmentDto? Assessment { get; init; }

    /// <summary>Gets the risk flag of the supplier.</summary>
    public SupplierRiskProfileDto? Risk { get; init; }
}
