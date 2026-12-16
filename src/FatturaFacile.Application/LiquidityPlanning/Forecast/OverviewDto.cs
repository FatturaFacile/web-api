// <copyright file="OverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Alerts;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The rolling cash forecast with its scenario and crisis indicators.</summary>
public sealed record OverviewDto
{
    /// <summary>Gets the first day of the forecast.</summary>
    public string AsOf { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets CH or IT.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the opening cash.</summary>
    public string OpeningCash { get; init; } = string.Empty;

    /// <summary>Gets the accounts of the opening cash.</summary>
    public IReadOnlyList<OpeningAccountDto> Accounts { get; init; } = [];

    /// <summary>Gets the baseline projection.</summary>
    public required ProjectionDto Baseline { get; init; }

    /// <summary>Gets the scenario projection.</summary>
    public ProjectionDto? Scenario { get; init; }

    /// <summary>Gets the scenario applied.</summary>
    public ScenarioInfoDto? ScenarioInfo { get; init; }

    /// <summary>Gets the 30, 60, 90 and 180 day summaries.</summary>
    public IReadOnlyList<HorizonDto> Horizons { get; init; } = [];

    /// <summary>Gets the indicators.</summary>
    public required IndicatorPairDto Indicators { get; init; }

    /// <summary>Gets the alerts open or acknowledged.</summary>
    public IReadOnlyList<LiquidityAlertDto> Alerts { get; init; } = [];
}
