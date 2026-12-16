// <copyright file="CreateScenarioCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Saves a what-if scenario.</summary>
public sealed record CreateScenarioCommand : ScenarioFields, ICommand<WhatIfScenarioDto>, ITransactionalRequest;
