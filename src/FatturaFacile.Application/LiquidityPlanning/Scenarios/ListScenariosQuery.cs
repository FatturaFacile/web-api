// <copyright file="ListScenariosQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Lists the saved what-if scenarios by name.</summary>
public sealed record ListScenariosQuery : IQuery<IReadOnlyList<WhatIfScenarioDto>>;
