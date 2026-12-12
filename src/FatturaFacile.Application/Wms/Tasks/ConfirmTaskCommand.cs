// <copyright file="ConfirmTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Confirms the whole planned quantity of a task in progress ("POST /api/v1/wms/tasks/{id}/confirm").
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record ConfirmTaskCommand(Guid TaskId) : ICommand<TaskDto>, ITransactionalRequest
{
    /// <summary>Gets the confirmed quantity, the planned one when not sent.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
