// <copyright file="VendorRatingResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A calculated vendor rating.</summary>
/// <param name="Score">The score, or <see langword="null"/> without any data.</param>
/// <param name="Tier">The tier.</param>
/// <param name="Components">The components.</param>
/// <param name="Weights">The weights applied.</param>
/// <param name="Sample">The sample sizes.</param>
public sealed record VendorRatingResult(
    decimal? Score,
    string? Tier,
    VendorRatingComponents Components,
    VendorRatingWeights Weights,
    VendorRatingSample Sample);
