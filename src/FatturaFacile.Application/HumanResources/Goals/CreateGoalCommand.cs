// <copyright file="CreateGoalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>
/// Creates a goal of the company, of a team or of an employee, optionally cascading from a parent goal of a higher level and with
/// its key results.
/// </summary>
public sealed record CreateGoalCommand : ICommand<GoalDto>, ITransactionalRequest
{
    /// <summary>Gets the cycle.</summary>
    public Optional<Guid?> GoalCycleId { get; init; }

    /// <summary>Gets the level (see <see cref="Domain.HumanResources.GoalLevels"/>).</summary>
    public Optional<string?> Level { get; init; }

    /// <summary>Gets the employee of an employee goal.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the team of a team goal.</summary>
    public Optional<Guid?> TeamId { get; init; }

    /// <summary>Gets the goal this one cascades from.</summary>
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

    /// <summary>Gets the key results.</summary>
    public IReadOnlyList<GoalKeyResultInput>? KeyResults { get; init; }
}
