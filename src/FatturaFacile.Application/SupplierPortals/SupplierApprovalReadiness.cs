// <copyright file="SupplierApprovalReadiness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Whether a supplier can be approved.</summary>
/// <param name="Blockers">What keeps it from approval.</param>
/// <param name="Assessment">The newest completed assessment.</param>
/// <param name="Risk">The risk flag.</param>
public sealed record SupplierApprovalReadiness(
    IReadOnlyList<SupplierOnboardingBlockerDto> Blockers,
    SupplierQualificationAssessment? Assessment,
    SupplierRiskProfile Risk);
