// <copyright file="VendorRatingProfileValuesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The values a rating is computed with.</summary>
/// <param name="Weights">The weights.</param>
/// <param name="Thresholds">The tier thresholds.</param>
/// <param name="WindowMonths">The rolling window in months.</param>
public sealed record VendorRatingProfileValuesDto(VendorRatingWeightsDto Weights, VendorRatingThresholdsDto Thresholds, int WindowMonths);
