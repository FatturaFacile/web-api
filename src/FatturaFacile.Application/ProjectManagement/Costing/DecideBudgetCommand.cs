// <copyright file="DecideBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Baselines, approves or rejects the budget of a project.</summary>
public sealed record DecideBudgetCommand : ICommand<BudgetDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the decision.</summary>
    public BudgetDecision Decision { get; init; }

    /// <summary>Gets the reason of a rejection.</summary>
    public Optional<string?> Reason { get; init; }
}
