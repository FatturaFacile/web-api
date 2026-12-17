// <copyright file="MpsImportSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>The figures of a demand import.</summary>
/// <param name="Schedules">The item schedules.</param>
/// <param name="ForecastBuckets">The buckets given a forecast.</param>
/// <param name="OrderBuckets">The buckets with orders.</param>
/// <param name="SkippedFrozenBuckets">The frozen buckets whose forecast was left.</param>
/// <param name="QuotaFallbackBuckets">The buckets filled from the sales targets.</param>
public sealed record MpsImportSummaryDto(int Schedules, int ForecastBuckets, int OrderBuckets, int SkippedFrozenBuckets, int QuotaFallbackBuckets);
