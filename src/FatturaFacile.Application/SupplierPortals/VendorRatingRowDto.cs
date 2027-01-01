// <copyright file="VendorRatingRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A supplier on the dashboard.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierCode">The code.</param>
/// <param name="SupplierName">The name.</param>
/// <param name="SupplierStatus">The status.</param>
/// <param name="QualificationStatus">The qualification.</param>
/// <param name="Rated">Whether it has a tier.</param>
/// <param name="SnapshotId">The current snapshot.</param>
/// <param name="Tier">The tier.</param>
/// <param name="TotalScore">The score.</param>
/// <param name="ScoreDelta">The change.</param>
/// <param name="PreviousTier">The tier before.</param>
/// <param name="BlockingIssues">Blocking compliance issues.</param>
/// <param name="ComputedAt">When it was computed.</param>
public sealed record VendorRatingRowDto(Guid SupplierId, string SupplierCode, string SupplierName, string SupplierStatus, string QualificationStatus, bool Rated, Guid? SnapshotId, string? Tier, string? TotalScore, string? ScoreDelta, string? PreviousTier, int BlockingIssues, DateTime? ComputedAt);
