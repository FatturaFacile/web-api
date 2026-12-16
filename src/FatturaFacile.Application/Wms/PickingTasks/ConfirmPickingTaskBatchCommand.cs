// <copyright file="ConfirmPickingTaskBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Confirms several stops of a task at their requested quantity ("POST /api/v1/wms/picking/tasks/{id}/confirm-batch").
/// </summary>
/// <param name="Id">The task.</param>
public sealed record ConfirmPickingTaskBatchCommand(Guid Id) : ICommand<PickingTaskDto>, ITransactionalRequest
{
    /// <summary>Gets the stops to confirm.</summary>
    public Optional<IReadOnlyList<string>?> LineIds { get; init; }
}
