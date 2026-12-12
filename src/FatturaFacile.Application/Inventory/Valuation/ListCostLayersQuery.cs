// <copyright file="ListCostLayersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Lists the FIFO cost layers (the legacy "InventoryCostLayerController::index").
/// </summary>
public sealed record ListCostLayersQuery : IQuery<GridPagedResult<InventoryCostLayerDto>>
{
    /// <summary>
    /// The page size when the client sends none.
    /// </summary>
    public const int DefaultPerPage = 50;

    /// <summary>
    /// The largest page size.
    /// </summary>
    public const int MaxPerPage = 200;

    /// <summary>
    /// Gets the item to keep.
    /// </summary>
    public Optional<Guid?> ItemId { get; init; }

    /// <summary>
    /// Gets the warehouse to keep.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the lot to keep.
    /// </summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>
    /// Gets a value indicating whether to keep only the layers that still hold stock.
    /// </summary>
    public bool OpenOnly { get; init; }

    /// <summary>
    /// Gets the page size (1 to 200).
    /// </summary>
    public Optional<int?> PerPage { get; init; }

    /// <summary>
    /// Gets the page number (from 1).
    /// </summary>
    public Optional<int?> Page { get; init; }
}
