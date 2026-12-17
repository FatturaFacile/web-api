// <copyright file="CmmsReliabilityMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Cmms;

/// <summary>The reliability figures of an asset, or of a group of assets, over a period.</summary>
/// <param name="FailuresCount">The number of failures.</param>
/// <param name="DowntimeMinutes">The downtime within the period.</param>
/// <param name="OperatingHours">The scheduled hours less the downtime.</param>
/// <param name="MttrHours">The mean time to restore, absent without failures.</param>
/// <param name="MtbfHours">The mean time between failures, absent without failures.</param>
/// <param name="AvailabilityPercentage">The availability.</param>
/// <param name="ActiveRepairMttrHours">The mean repair time, absent without timed repairs.</param>
public sealed record CmmsReliabilityMetrics(
    int FailuresCount,
    int DowntimeMinutes,
    decimal OperatingHours,
    decimal? MttrHours,
    decimal? MtbfHours,
    decimal AvailabilityPercentage,
    decimal? ActiveRepairMttrHours);
