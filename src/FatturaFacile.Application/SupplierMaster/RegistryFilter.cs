// <copyright file="RegistryFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The filters and the order of the supplier registry.</summary>
/// <param name="Country">CH or IT.</param>
/// <param name="QualificationStatus">The form status.</param>
/// <param name="RatingTier">A, B, C or D.</param>
/// <param name="Certification">expiring or expired.</param>
/// <param name="PoBlocked">Only suppliers blocked for issue.</param>
/// <param name="Search">A part of the name, code or VAT number.</param>
/// <param name="Sort">The sort column.</param>
/// <param name="Direction">asc or desc.</param>
public sealed record RegistryFilter(
    string? Country = null,
    string? QualificationStatus = null,
    string? RatingTier = null,
    string? Certification = null,
    bool? PoBlocked = null,
    string? Search = null,
    string? Sort = null,
    string? Direction = null);
