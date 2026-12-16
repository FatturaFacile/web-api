// <copyright file="ExposureSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The exposure of all the foreign currencies in the reporting currency.</summary>
public sealed record ExposureSummaryDto
{
    /// <summary>Gets the net exposure.</summary>
    public decimal NetExposureReporting { get; init; }

    /// <summary>Gets the coverage of the hedges.</summary>
    public decimal ForwardCoverageReporting { get; init; }

    /// <summary>Gets the exposure left after the hedges.</summary>
    public decimal UncoveredExposureReporting { get; init; }

    /// <summary>Gets the overall hedge ratio in percent, or <see langword="null"/> when there is no exposure.</summary>
    public decimal? HedgeRatioOverall { get; init; }

    /// <summary>Gets the currencies that have no rate to the reporting currency and are left out of the totals.</summary>
    public IReadOnlyList<string> CurrenciesWithoutRate { get; init; } = [];
}
