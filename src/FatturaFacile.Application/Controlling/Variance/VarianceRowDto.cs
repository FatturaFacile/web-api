// <copyright file="VarianceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>One group of the variance analysis.</summary>
public sealed record VarianceRowDto
{
    /// <summary>Gets the key of the group.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the name of the group.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the actuals, or the estimate of the year in the full year mode.</summary>
    public required VarianceFigureDto Actual { get; init; }

    /// <summary>Gets the budget.</summary>
    public required VarianceFigureDto Budget { get; init; }

    /// <summary>Gets the rolling forecast of the period.</summary>
    public required VarianceFigureDto Forecast { get; init; }

    /// <summary>Gets the actuals of the previous year.</summary>
    public required VarianceFigureDto PriorYear { get; init; }

    /// <summary>Gets the rolling forecast of the whole year.</summary>
    public required VarianceFigureDto Eac { get; init; }

    /// <summary>Gets the actual margin less the budget margin.</summary>
    public decimal Variance { get; init; }

    /// <summary>Gets the variance as a percentage of the budget margin.</summary>
    public decimal VariancePercent { get; init; }

    /// <summary>Gets a value indicating whether the variance is not negative.</summary>
    public bool Favorable { get; init; }
}
