// <copyright file="ShortPickingTaskLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Closes a stop with less than requested: moves what was found, corrects the book stock of the bin and reports what other
/// bins could cover ("POST /api/v1/wms/picking/task-lines/{id}/short").
/// </summary>
/// <param name="LineId">The stop.</param>
public sealed record ShortPickingTaskLineCommand(Guid LineId) : ICommand<PickingShortResultDto>, ITransactionalRequest
{
    /// <summary>Gets the quantity found.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets why less was found.</summary>
    public Optional<string?> Reason { get; init; }
}
