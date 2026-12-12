// <copyright file="SkipTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Sends a task back to the queue ("POST /api/v1/wms/tasks/{id}/skip").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record SkipTaskCommand(Guid TaskId) : ICommand<TaskDto>, ITransactionalRequest
{
    /// <summary>Gets why the operator cannot do the task.</summary>
    public Optional<string?> Reason { get; init; }
}
