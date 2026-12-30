// <copyright file="BiOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The figures of the landing page of the module.</summary>
/// <param name="Dashboards">The dashboards the caller can open.</param>
/// <param name="SavedQueries">The saved queries the caller can open.</param>
/// <param name="ScheduledQueries">Those that are snapshotted on a schedule.</param>
/// <param name="CalculatedMeasures">The calculated measures of the company.</param>
/// <param name="RecentDashboards">The dashboards changed last.</param>
/// <param name="FailedSnapshots">The latest failed snapshots.</param>
public sealed record BiOverviewDto(
    int Dashboards,
    int SavedQueries,
    int ScheduledQueries,
    int CalculatedMeasures,
    IReadOnlyList<RecentDashboardDto> RecentDashboards,
    IReadOnlyList<FailedSnapshotDto> FailedSnapshots);
