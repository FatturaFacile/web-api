// <copyright file="ItemFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>The changeable fields of an item.</summary>
public abstract record ItemFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the type.</summary>
    public Optional<string?> ItemType { get; init; }

    /// <summary>Gets the procurement type.</summary>
    public Optional<string?> ProcurementType { get; init; }

    /// <summary>Gets the inventory item.</summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>Gets the default warehouse.</summary>
    public Optional<Guid?> DefaultWarehouseId { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>Gets the standard cost.</summary>
    public Optional<decimal?> StandardCost { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public Optional<decimal?> SafetyStock { get; init; }

    /// <summary>Gets the minimum lot size.</summary>
    public Optional<decimal?> MinLotSize { get; init; }

    /// <summary>Gets the maximum lot size.</summary>
    public Optional<decimal?> MaxLotSize { get; init; }

    /// <summary>Gets the lot size multiple.</summary>
    public Optional<decimal?> LotSizeMultiple { get; init; }

    /// <summary>Gets the lead time in days.</summary>
    public Optional<int?> LeadTimeDays { get; init; }

    /// <summary>Gets the origin status.</summary>
    public Optional<string?> OriginStatus { get; init; }

    /// <summary>Gets the ex works price.</summary>
    public Optional<decimal?> ExwPrice { get; init; }

    /// <summary>Gets whether the item is in use.</summary>
    public Optional<bool?> IsActive { get; init; }
}
