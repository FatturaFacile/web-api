// <copyright file="WhereUsedImpactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Items;

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>Where an item is used and what is open on it and on its parents.</summary>
public sealed record WhereUsedImpactDto
{
    /// <summary>Gets the item.</summary>
    public Guid ItemId { get; init; }

    /// <summary>Gets the code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the effective date.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the parents at every level.</summary>
    public IReadOnlyList<ImplosionParentDto> Parents { get; init; } = [];

    /// <summary>Gets the final products.</summary>
    public IReadOnlyList<ImplosionTopDto> TopLevel { get; init; } = [];

    /// <summary>Gets the open purchase orders.</summary>
    public IReadOnlyList<OpenPurchaseOrderDto> OpenPurchaseOrders { get; init; } = [];

    /// <summary>Gets the open production orders.</summary>
    public IReadOnlyList<OpenProductionOrderDto> OpenProductionOrders { get; init; } = [];

    /// <summary>Gets the stock.</summary>
    public IReadOnlyList<WarehouseStockDto> WarehouseStockLots { get; init; } = [];
}
