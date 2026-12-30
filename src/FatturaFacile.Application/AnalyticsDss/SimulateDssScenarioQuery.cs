// <copyright file="SimulateDssScenarioQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Simulates a what-if scenario; nothing is stored.</summary>
/// <param name="Filter">The global filter.</param>
/// <param name="Scenario">The sliders; required.</param>
public sealed record SimulateDssScenarioQuery(DssFilterInput Filter, DssScenarioInput? Scenario) : IQuery<DssSimulationDto>;
