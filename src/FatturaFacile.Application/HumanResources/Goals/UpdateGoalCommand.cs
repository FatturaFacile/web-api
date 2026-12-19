// <copyright file="UpdateGoalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Changes the title, weight, due date, status or parent of a goal of a cycle that is not closed.</summary>
public sealed record UpdateGoalCommand : ICommand<GoalDto>, ITransactionalRequest
{
    /// <summary>Gets the goal.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the goal this one cascades from; null makes it a top goal.</summary>
    public Optional<Guid?> ParentGoalId { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the weight among the sibling goals.</summary>
    public Optional<decimal?> Weight { get; init; }

    /// <summary>Gets the due day.</summary>
    public Optional<DateOnly?> DueOn { get; init; }

    /// <summary>Gets the status (see <see cref="Domain.HumanResources.GoalStatuses"/>).</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the fields of a new goal that were sent and cannot be changed (cycle, level, employee, team, key results).</summary>
    public IReadOnlyList<string> Prohibited { get; init; } = [];
}
