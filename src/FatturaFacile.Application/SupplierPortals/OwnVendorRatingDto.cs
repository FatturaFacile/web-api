// <copyright file="OwnVendorRatingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The rating a supplier sees about itself.</summary>
/// <param name="Rated">Whether there is a tier.</param>
/// <param name="Tier">The tier.</param>
/// <param name="TotalScore">The score.</param>
/// <param name="PreviousTier">The tier before.</param>
/// <param name="ScoreDelta">The change.</param>
/// <param name="PeriodFrom">First day of the window.</param>
/// <param name="PeriodTo">Last day of the window.</param>
/// <param name="ComputedAt">When it was computed.</param>
/// <param name="Thresholds">The tier thresholds.</param>
/// <param name="Kpis">The KPIs, without price benchmarks.</param>
/// <param name="BlockingReasons">The blocking issues.</param>
/// <param name="Hints">What to improve.</param>
public sealed record OwnVendorRatingDto(bool Rated, string? Tier, string? TotalScore, string? PreviousTier, string? ScoreDelta, DateOnly? PeriodFrom, DateOnly? PeriodTo, DateTime? ComputedAt, VendorRatingThresholdsDto? Thresholds, IReadOnlyList<VendorRatingKpiDto> Kpis, IReadOnlyList<BlockingIssueDto> BlockingReasons, IReadOnlyList<VendorRatingHintDto> Hints);
