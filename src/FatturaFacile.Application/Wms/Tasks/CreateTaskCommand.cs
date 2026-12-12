// <copyright file="CreateTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Creates a task ("POST /api/v1/wms/tasks").
/// </summary>
public sealed record CreateTaskCommand : ICommand<TaskDto>, ITransactionalRequest, ITaskBody
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the kind of work.</summary>
    public Optional<string?> TaskType { get; init; }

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
