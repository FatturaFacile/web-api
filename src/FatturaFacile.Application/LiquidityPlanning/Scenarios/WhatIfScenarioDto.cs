// <copyright file="WhatIfScenarioDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>A saved what-if scenario (Laravel "ScenarioResource").</summary>
public sealed record WhatIfScenarioDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the levers.</summary>
    public LeversDto Levers { get; init; } = new();

    /// <summary>Gets when the scenario was saved.</summary>
    public DateTime? CreatedAt { get; init; }
}
