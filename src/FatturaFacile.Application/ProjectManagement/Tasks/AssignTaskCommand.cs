// <copyright file="AssignTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Assigns a member of the company to a task; assigning again updates the hours.</summary>
public sealed record AssignTaskCommand : ICommand<TaskAssignmentDto>, ITransactionalRequest
{
    /// <summary>Gets the task.</summary>
    public Guid TaskId { get; init; }

    /// <summary>Gets the person.</summary>
    public Optional<Guid?> UserId { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public Optional<decimal?> AllocatedHours { get; init; }

    /// <summary>Gets the role.</summary>
    public Optional<string?> RoleDescription { get; init; }
}
