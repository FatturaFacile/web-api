// <copyright file="CopqAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>The cost of poor quality analytics.</summary>
/// <param name="Kpis">The indicators.</param>
/// <param name="Breakdown">The cost by kind.</param>
/// <param name="ByPeriod">By month, oldest first.</param>
/// <param name="BySeverity">By severity.</param>
/// <param name="BySourceType">By source type.</param>
/// <param name="ByDisposition">By disposition.</param>
/// <param name="ByProduct">The ten costliest products.</param>
/// <param name="BySupplier">The ten costliest suppliers.</param>
public sealed record CopqAnalyticsDto(
    CopqKpisDto Kpis,
    CopqBreakdownDto Breakdown,
    IReadOnlyList<CopqGroupDto> ByPeriod,
    IReadOnlyList<CopqGroupDto> BySeverity,
    IReadOnlyList<CopqGroupDto> BySourceType,
    IReadOnlyList<CopqGroupDto> ByDisposition,
    IReadOnlyList<CopqGroupDto> ByProduct,
    IReadOnlyList<CopqGroupDto> BySupplier);
