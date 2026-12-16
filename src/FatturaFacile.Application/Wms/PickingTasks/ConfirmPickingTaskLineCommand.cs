// <copyright file="ConfirmPickingTaskLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Confirms a stop: frees the stock hold and moves the goods to the staging bin of the wave
/// ("POST /api/v1/wms/picking/task-lines/{id}/confirm").
/// </summary>
/// <param name="LineId">The stop.</param>
public sealed record ConfirmPickingTaskLineCommand(Guid LineId) : ICommand<PickingTaskLineDto>, ITransactionalRequest
{
    /// <summary>Gets the quantity taken; the requested one when absent.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
