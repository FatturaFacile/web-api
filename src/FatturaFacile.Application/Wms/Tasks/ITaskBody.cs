// <copyright file="ITaskBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The fields shared by creating and changing a task (Laravel "TaskRequest").
/// </summary>
public interface ITaskBody
{
    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; }

    /// <summary>Gets the stock item.</summary>
    public Optional<Guid?> StockItemId { get; }

    /// <summary>Gets the source bin.</summary>
    public Optional<Guid?> SourceBinId { get; }

    /// <summary>Gets the destination bin.</summary>
    public Optional<Guid?> DestinationBinId { get; }

    /// <summary>Gets the planned quantity.</summary>
    public Optional<decimal?> PlannedQuantity { get; }

    /// <summary>Gets the operator.</summary>
    public Optional<Guid?> AssignedTo { get; }

    /// <summary>Gets the reference.</summary>
    public Optional<string?> Reference { get; }

    /// <summary>Gets when the task is due.</summary>
    public Optional<DateTime?> DueAt { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
