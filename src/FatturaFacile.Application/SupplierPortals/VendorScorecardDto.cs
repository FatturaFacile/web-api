// <copyright file="VendorScorecardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The scorecard of a supplier.</summary>
/// <param name="Supplier">The supplier.</param>
/// <param name="Current">The current rating.</param>
/// <param name="Trend">The latest ratings, oldest first.</param>
/// <param name="Profile">The profile in force.</param>
public sealed record VendorScorecardDto(VendorRatingSupplierDto Supplier, VendorRatingSnapshotDto? Current, IReadOnlyList<VendorRatingTrendPointDto> Trend, VendorRatingProfileValuesDto Profile);
