// <copyright file="PickingTaskLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PickingWaves;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>A stop of a pick task.</summary>
public sealed record PickingTaskLineDto
{
    /// <summary>Gets the stop.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the task.</summary>
    public Guid PickingTaskId { get; init; }

    /// <summary>Gets the wave.</summary>
    public Guid PickingWaveId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the order line.</summary>
    public Guid? SalesOrderItemId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the bin to take from.</summary>
    public Guid SourceBinId { get; init; }

    /// <summary>Gets the cart compartment.</summary>
    public Guid? TargetCartSlotId { get; init; }

    /// <summary>Gets the position in the walk.</summary>
    public int RouteSequence { get; init; }

    /// <summary>Gets the walk from the previous stop.</summary>
    public decimal StepDistanceMeters { get; init; }

    /// <summary>Gets the quantity to take.</summary>
    public decimal QuantityRequested { get; init; }

    /// <summary>Gets the quantity taken.</summary>
    public decimal QuantityPicked { get; init; }

    /// <summary>Gets the quantity not found.</summary>
    public decimal QuantityShort { get; init; }

    /// <summary>Gets why less was taken.</summary>
    public string? ShortReason { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the operator that picked it.</summary>
    public Guid? PickedByUserId { get; init; }

    /// <summary>Gets when it was picked.</summary>
    public DateTime? PickedAt { get; init; }

    /// <summary>Gets the stock adjustment that corrected a shortfall.</summary>
    public string? AdjustmentReference { get; init; }

    /// <summary>Gets the floor position of the bin, for the route map.</summary>
    public PickingWaveLocationDto? Location { get; init; }

    /// <summary>Gets the bin.</summary>
    public PickingTaskBinDto? Bin { get; init; }

    /// <summary>Gets the item.</summary>
    public PickingTaskItemDto? Item { get; init; }

    /// <summary>Gets the cart compartment.</summary>
    public PickingTaskSlotDto? TargetSlot { get; init; }

    /// <summary>Gets the shares of a batch stop.</summary>
    public IReadOnlyList<PickingTaskAllocationDto> Allocations { get; init; } = [];
}
