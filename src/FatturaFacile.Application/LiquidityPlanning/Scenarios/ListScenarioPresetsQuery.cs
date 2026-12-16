// <copyright file="ListScenarioPresetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Lists the built-in what-if presets.</summary>
public sealed record ListScenarioPresetsQuery : IQuery<IReadOnlyList<ScenarioPresetDto>>;
