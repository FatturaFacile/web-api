// <copyright file="RatingHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A past rating.</summary>
/// <param name="Id">The snapshot.</param>
/// <param name="CalculatedAt">When.</param>
/// <param name="Trigger">What asked for it.</param>
/// <param name="Score">The score.</param>
/// <param name="Tier">The tier.</param>
/// <param name="Components">The components.</param>
public sealed record RatingHistoryDto(Guid Id, DateTime CalculatedAt, string Trigger, decimal Score, string Tier, VendorRatingComponents Components);
