// <copyright file="VendorRatingProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The rating profile of the company.</summary>
/// <param name="Id">The profile.</param>
/// <param name="Weights">The weights.</param>
/// <param name="Thresholds">The tier thresholds.</param>
/// <param name="WindowMonths">The rolling window in months.</param>
/// <param name="UpdatedBy">Who changed it last.</param>
/// <param name="UpdatedAt">When it changed.</param>
public sealed record VendorRatingProfileDto(Guid Id, VendorRatingWeightsDto Weights, VendorRatingThresholdsDto Thresholds, int WindowMonths, Guid? UpdatedBy, DateTime? UpdatedAt);
