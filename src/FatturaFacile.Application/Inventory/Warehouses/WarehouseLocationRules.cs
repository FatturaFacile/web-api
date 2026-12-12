// <copyright file="WarehouseLocationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The limits and the allowed values of the location endpoints (the legacy "StoreWarehouseLocationRequest",
/// "BulkGenerateLocationsRequest" and "UpdateWarehouseZoneRequest").
/// </summary>
public static class WarehouseLocationRules
{
    /// <summary>
    /// The largest number of bins that one bulk generation creates.
    /// </summary>
    public const int MaxBulkBins = 5000;

    /// <summary>
    /// The zone types that a single location may create.
    /// </summary>
    public static readonly IReadOnlyList<string> StoreZoneTypes = ["receiving", "storage", "picking", "packing", "shipping", "quarantine", "transit"];

    /// <summary>
    /// The zone types that a bulk generation may create.
    /// </summary>
    public static readonly IReadOnlyList<string> BulkZoneTypes = [.. StoreZoneTypes, "bulk", "cold", "hazmat", "high_value"];

    /// <summary>
    /// The zone types that an existing zone may be changed to.
    /// </summary>
    public static readonly IReadOnlyList<string> UpdateZoneTypes = ["receiving", "storage", "picking", "packing", "shipping", "quarantine", "scrap_expired", "transit"];
}
