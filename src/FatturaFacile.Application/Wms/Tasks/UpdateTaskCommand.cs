// <copyright file="UpdateTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Changes an open or assigned task ("PUT /api/v1/wms/tasks/{id}"); the warehouse and the type never change.
/// </summary>
/// <param name="TaskId">The task.</param>
public sealed record UpdateTaskCommand(Guid TaskId) : ICommand<TaskDto>, ITransactionalRequest, ITaskBody
{
    /// <inheritdoc/>
    public Optional<int?> Priority { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> StockItemId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> SourceBinId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> DestinationBinId { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> PlannedQuantity { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> AssignedTo { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Reference { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> DueAt { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
