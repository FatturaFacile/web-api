// <copyright file="SupplierPortalSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The figures of the supplier portal dashboard.</summary>
/// <param name="OnboardingsByStatus">Onboardings per status.</param>
/// <param name="DocumentsToReview">Documents waiting.</param>
/// <param name="DocumentsExpiring">Documents expiring within 30 days or expired.</param>
/// <param name="BankChangesPending">Open bank changes.</param>
/// <param name="SuppliersByRisk">Suppliers per risk level.</param>
public sealed record SupplierPortalSummaryDto(IReadOnlyDictionary<string, int> OnboardingsByStatus, int DocumentsToReview, int DocumentsExpiring, int BankChangesPending, IReadOnlyDictionary<string, int> SuppliersByRisk);
