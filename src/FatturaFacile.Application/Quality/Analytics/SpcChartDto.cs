// <copyright file="SpcChartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.ControlPlans;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>The control chart of a quantitative parameter.</summary>
/// <param name="Parameter">The parameter with its limits.</param>
/// <param name="Points">The inspections, oldest first.</param>
/// <param name="CenterLine">The center line.</param>
/// <param name="Ucl">The upper control limit.</param>
/// <param name="Lcl">The lower control limit.</param>
/// <param name="RangeCenter">The mean range.</param>
/// <param name="RangeUcl">The upper control limit of the range.</param>
/// <param name="RangeLcl">The lower control limit of the range.</param>
/// <param name="Sigma">The standard deviation.</param>
/// <param name="Mean">The mean.</param>
/// <param name="Cp">The capability.</param>
/// <param name="Cpk">The centred capability.</param>
/// <param name="OutOfSpecPct">The share of values outside the specification.</param>
/// <param name="SampleCount">The number of values.</param>
/// <param name="SubgroupCount">The number of subgroups.</param>
public sealed record SpcChartDto(
    ControlPlanParameterDto Parameter,
    IReadOnlyList<SpcPointDto> Points,
    decimal? CenterLine,
    decimal? Ucl,
    decimal? Lcl,
    decimal? RangeCenter,
    decimal? RangeUcl,
    decimal? RangeLcl,
    decimal? Sigma,
    decimal? Mean,
    decimal? Cp,
    decimal? Cpk,
    decimal OutOfSpecPct,
    int SampleCount,
    int SubgroupCount);
