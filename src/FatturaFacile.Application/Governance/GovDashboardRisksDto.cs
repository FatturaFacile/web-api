// <copyright file="GovDashboardRisksDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The risk figures.</summary>
/// <param name="Total">The live risks.</param>
/// <param name="ByStatus">All risks by status.</param>
/// <param name="ByRating">Live risks by rating.</param>
/// <param name="ReviewOverdue">Live risks past their review date.</param>
/// <param name="Heatmap">The 25 cells, likelihood 5 to 1, impact 1 to 5.</param>
public sealed record GovDashboardRisksDto(
    int Total,
    IReadOnlyDictionary<string, int> ByStatus,
    IReadOnlyDictionary<string, int> ByRating,
    int ReviewOverdue,
    IReadOnlyList<GovHeatmapCellDto> Heatmap);
