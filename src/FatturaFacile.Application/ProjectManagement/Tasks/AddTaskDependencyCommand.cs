// <copyright file="AddTaskDependencyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Adds a predecessor to a task.</summary>
public sealed record AddTaskDependencyCommand : ICommand<TaskDependencyDto>, ITransactionalRequest
{
    /// <summary>Gets the successor task.</summary>
    public Guid TaskId { get; init; }

    /// <summary>Gets the predecessor task.</summary>
    public Optional<Guid?> PredecessorTaskId { get; init; }

    /// <summary>Gets the type of link.</summary>
    public Optional<string?> DependencyType { get; init; }

    /// <summary>Gets the lag in days.</summary>
    public Optional<int?> LagDays { get; init; }
}
