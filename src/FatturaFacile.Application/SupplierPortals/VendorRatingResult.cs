// <copyright file="VendorRatingResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A computed rating that is not stored yet.</summary>
/// <param name="Score">The score.</param>
/// <param name="Tier">The tier.</param>
/// <param name="Kpis">The breakdown.</param>
/// <param name="BlockingReasons">The blocking issues.</param>
/// <param name="Rules">The rules used.</param>
/// <param name="PeriodFrom">First day.</param>
/// <param name="PeriodTo">Last day.</param>
public sealed record VendorRatingResult(decimal? Score, string? Tier, IReadOnlyList<VendorRatingKpiDto> Kpis, IReadOnlyList<BlockingIssueDto> BlockingReasons, VendorRatingRules Rules, DateOnly PeriodFrom, DateOnly PeriodTo);
