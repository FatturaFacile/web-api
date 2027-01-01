// <copyright file="VendorRatingProfileInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A change of the rating profile.</summary>
/// <param name="Weights">The weights.</param>
/// <param name="Thresholds">The tier thresholds.</param>
/// <param name="WindowMonths">The rolling window; unchanged when empty.</param>
public sealed record VendorRatingProfileInput(VendorRatingWeightsInput? Weights, VendorRatingThresholdsInput? Thresholds, int? WindowMonths);
