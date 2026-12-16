// <copyright file="DeleteScenarioCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>Removes a what-if scenario (soft delete).</summary>
/// <param name="Id">The scenario.</param>
public sealed record DeleteScenarioCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
