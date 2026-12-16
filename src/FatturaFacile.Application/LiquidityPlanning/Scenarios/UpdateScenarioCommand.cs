// <copyright file="UpdateScenarioCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Replaces a what-if scenario.</summary>
public sealed record UpdateScenarioCommand : ScenarioFields, ICommand<WhatIfScenarioDto>, ITransactionalRequest
{
    /// <summary>Gets the scenario.</summary>
    public Guid Id { get; init; }
}
