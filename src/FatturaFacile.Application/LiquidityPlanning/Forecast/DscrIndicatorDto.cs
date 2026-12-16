// <copyright file="DscrIndicatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The debt service coverage ratio over the horizon.</summary>
public sealed record DscrIndicatorDto
{
    /// <summary>Gets the ratio, null without debt service.</summary>
    public string? Value { get; init; }

    /// <summary>Gets not_applicable, critical, warning or healthy.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the operating cash flow.</summary>
    public string OperatingCashFlow { get; init; } = string.Empty;

    /// <summary>Gets the debt service.</summary>
    public required DebtServiceDto DebtService { get; init; }

    /// <summary>Gets the thresholds.</summary>
    public required DscrThresholdsDto Thresholds { get; init; }

    /// <summary>Gets the horizon.</summary>
    public int HorizonDays { get; init; }

    /// <summary>Gets the detail.</summary>
    public IReadOnlyList<DscrLineDto> Lines { get; init; } = [];
}
