// <copyright file="CmmsSparePartFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>The fields of a spare part as sent.</summary>
public abstract record CmmsSparePartFields
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the recommended quantity.</summary>
    public Optional<decimal?> RecommendedQuantity { get; init; }

    /// <summary>Gets whether the part is critical.</summary>
    public Optional<bool?> IsCritical { get; init; }

    /// <summary>Gets the delivery days.</summary>
    public Optional<int?> LeadTimeDays { get; init; }

    /// <summary>Gets the reorder point.</summary>
    public Optional<decimal?> ReorderPoint { get; init; }

    /// <summary>Gets the minimum stock.</summary>
    public Optional<decimal?> MinStock { get; init; }

    /// <summary>Gets the safety stock.</summary>
    public Optional<decimal?> SafetyStock { get; init; }

    /// <summary>Gets the quantity to order.</summary>
    public Optional<decimal?> ReorderQuantity { get; init; }
}
