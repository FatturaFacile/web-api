// <copyright file="VendorRatingSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A stored rating.</summary>
/// <param name="Id">The snapshot.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="PeriodFrom">First day of the window.</param>
/// <param name="PeriodTo">Last day of the window.</param>
/// <param name="Trigger">EVENT, SCHEDULED or MANUAL.</param>
/// <param name="TotalScore">The score.</param>
/// <param name="Tier">The tier.</param>
/// <param name="PreviousScore">The score before.</param>
/// <param name="PreviousTier">The tier before.</param>
/// <param name="ScoreDelta">The change.</param>
/// <param name="IsLatest">Whether it is the current rating.</param>
/// <param name="Kpis">The KPI breakdown.</param>
/// <param name="Profile">The profile used.</param>
/// <param name="BlockingReasons">The blocking compliance issues.</param>
/// <param name="ComputedAt">When it was computed.</param>
public sealed record VendorRatingSnapshotDto(Guid Id, Guid SupplierId, DateOnly PeriodFrom, DateOnly PeriodTo, string Trigger, string? TotalScore, string? Tier, string? PreviousScore, string? PreviousTier, string? ScoreDelta, bool IsLatest, IReadOnlyList<VendorRatingKpiDto> Kpis, VendorRatingProfileValuesDto? Profile, IReadOnlyList<BlockingIssueDto> BlockingReasons, DateTime ComputedAt);
