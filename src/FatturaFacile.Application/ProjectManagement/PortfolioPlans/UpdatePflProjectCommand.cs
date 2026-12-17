// <copyright file="UpdatePflProjectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Changes a portfolio project; only the sent fields change.</summary>
public sealed record UpdatePflProjectCommand : PflProjectFields, ICommand<PflProjectDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public Optional<decimal?> PlannedHours { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public Optional<decimal?> ActualHours { get; init; }

    /// <summary>Gets the planned cost.</summary>
    public Optional<decimal?> PlannedCost { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public Optional<decimal?> ActualCost { get; init; }

    /// <summary>Gets the planned revenue.</summary>
    public Optional<decimal?> PlannedRevenue { get; init; }

    /// <summary>Gets the progress.</summary>
    public Optional<decimal?> PercentComplete { get; init; }
}
