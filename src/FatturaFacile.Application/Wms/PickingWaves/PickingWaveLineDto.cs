// <copyright file="PickingWaveLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>A stop of a pick task.</summary>
public sealed record PickingWaveLineDto
{
    /// <summary>Gets the stop.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the order line.</summary>
    public Guid? SalesOrderItemId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; init; }

    /// <summary>Gets the code of the item.</summary>
    public string? Sku { get; init; }

    /// <summary>Gets the name of the item.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the lot number.</summary>
    public string? LotNumber { get; init; }

    /// <summary>Gets the bin.</summary>
    public Guid SourceBinId { get; init; }

    /// <summary>Gets the bin code.</summary>
    public string? BinCode { get; init; }

    /// <summary>Gets the compartment.</summary>
    public Guid? TargetCartSlotId { get; init; }

    /// <summary>Gets the position in the walk.</summary>
    public int RouteSequence { get; init; }

    /// <summary>Gets the walk from the previous stop.</summary>
    public decimal StepDistanceMeters { get; init; }

    /// <summary>Gets the quantity to take.</summary>
    public decimal QuantityRequested { get; init; }

    /// <summary>Gets the quantity taken.</summary>
    public decimal QuantityPicked { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the shares of a batch stop.</summary>
    public IReadOnlyList<PickingWaveAllocationDto> Allocations { get; init; } = [];
}
