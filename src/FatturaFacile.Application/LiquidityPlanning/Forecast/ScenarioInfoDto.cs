// <copyright file="ScenarioInfoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The scenario applied to an overview.</summary>
public sealed record ScenarioInfoDto
{
    /// <summary>Gets the saved scenario, null for ad-hoc levers.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the name of the saved scenario.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the levers applied.</summary>
    public LeversDto? Levers { get; init; }
}
