// <copyright file="AssignTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Assigns an open or assigned task to a member of the company ("POST /api/v1/wms/tasks/{id}/assign").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record AssignTaskCommand(Guid TaskId) : ICommand<TaskDto>, ITransactionalRequest
{
    /// <summary>Gets the operator.</summary>
    public Optional<Guid?> UserId { get; init; }
}
