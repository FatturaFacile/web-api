// <copyright file="EligibilityRating.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rating an evaluation looked at.</summary>
/// <param name="Score">The score.</param>
/// <param name="Tier">The tier.</param>
public sealed record EligibilityRating(decimal? Score, string? Tier);
