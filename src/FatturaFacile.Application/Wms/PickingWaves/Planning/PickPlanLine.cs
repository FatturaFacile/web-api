// <copyright file="PickPlanLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>A planned stop.</summary>
public sealed class PickPlanLine
{
    /// <summary>Gets the order of a single-order stop.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the order line of a single-order stop.</summary>
    public Guid? SalesOrderItemId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the stock item.</summary>
    public Guid StockItemId { get; init; }

    /// <summary>Gets the bin.</summary>
    public Guid BinId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets the cart compartment.</summary>
    public Guid? SlotId { get; init; }

    /// <summary>Gets the shares of a batch stop.</summary>
    public IList<PickPlanShare> Shares { get; } = [];

    /// <summary>Gets or sets the position in the walk.</summary>
    public int RouteSequence { get; set; }

    /// <summary>Gets or sets the walk from the previous stop.</summary>
    public decimal StepDistanceMeters { get; set; }
}
