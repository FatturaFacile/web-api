// <copyright file="DssSimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Dss;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The result of a what-if simulation, with its inputs so that it can be reproduced offline.</summary>
public sealed record DssSimulationDto
{
    /// <summary>Gets the reporting currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the period.</summary>
    public required DssRangeDto Period { get; init; }

    /// <summary>Gets the actuals the simulation starts from.</summary>
    public required IReadOnlyDictionary<string, decimal> Inputs { get; init; }

    /// <summary>Gets the scenario.</summary>
    public required DssScenarioDto Scenario { get; init; }

    /// <summary>Gets the figures without the scenario.</summary>
    public required WhatIfFigures Baseline { get; init; }

    /// <summary>Gets the figures with the scenario.</summary>
    public required WhatIfFigures Simulated { get; init; }

    /// <summary>Gets the change.</summary>
    public required WhatIfDelta Delta { get; init; }
}
