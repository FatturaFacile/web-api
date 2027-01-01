// <copyright file="VendorRatingThresholdsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The tier thresholds sent by the caller.</summary>
/// <param name="A">Tier A.</param>
/// <param name="B">Tier B.</param>
/// <param name="C">Tier C.</param>
public sealed record VendorRatingThresholdsInput(decimal? A, decimal? B, decimal? C);
