// <copyright file="ShortTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Closes a task in progress with less than planned ("POST /api/v1/wms/tasks/{id}/short").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record ShortTaskCommand(Guid TaskId) : ICommand<TaskDto>, ITransactionalRequest
{
    /// <summary>Gets the handled quantity, zero allowed.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets why less was handled.</summary>
    public Optional<string?> Reason { get; init; }
}
