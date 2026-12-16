// <copyright file="WaterfallDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The bridge from the budget margin to the actual margin.</summary>
public sealed record WaterfallDto
{
    /// <summary>Gets the budget.</summary>
    public Guid BudgetId { get; init; }

    /// <summary>Gets the rolling forecast.</summary>
    public Guid? ForecastId { get; init; }

    /// <summary>Gets the period mode.</summary>
    public string PeriodMode { get; init; } = string.Empty;

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the budget figures.</summary>
    public required BridgeFiguresDto Budget { get; init; }

    /// <summary>Gets the actual figures.</summary>
    public required BridgeFiguresDto Actual { get; init; }

    /// <summary>Gets the steps, from the budget margin to the actual margin.</summary>
    public IReadOnlyList<BridgeStepDto> Steps { get; init; } = [];

    /// <summary>Gets the rounding booked on the largest effect.</summary>
    public decimal ResidualAdjustment { get; init; }
}
