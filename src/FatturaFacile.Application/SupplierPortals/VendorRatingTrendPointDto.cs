// <copyright file="VendorRatingTrendPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One point of the trend line.</summary>
/// <param name="SnapshotId">The snapshot.</param>
/// <param name="PeriodTo">Last day of the window.</param>
/// <param name="ComputedAt">When it was computed.</param>
/// <param name="Trigger">The trigger.</param>
/// <param name="TotalScore">The score.</param>
/// <param name="Tier">The tier.</param>
public sealed record VendorRatingTrendPointDto(Guid SnapshotId, DateOnly PeriodTo, DateTime ComputedAt, string Trigger, string? TotalScore, string? Tier);
