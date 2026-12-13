// <copyright file="WmsScanWorkflows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The scanning flows.
/// </summary>
public static class WmsScanWorkflows
{
    /// <summary>Decoding and resolving a code.</summary>
    public const string Lookup = "lookup";

    /// <summary>Goods receiving.</summary>
    public const string Receiving = "receiving";

    /// <summary>Putaway.</summary>
    public const string Putaway = "putaway";

    /// <summary>Picking.</summary>
    public const string Picking = "picking";

    /// <summary>Packing.</summary>
    public const string Packing = "packing";

    /// <summary>Inventory counting.</summary>
    public const string InventoryCount = "inventory_count";

    /// <summary>Stock transfer.</summary>
    public const string Transfer = "transfer";

    /// <summary>Gets every flow.</summary>
    public static IReadOnlyList<string> All { get; } = [Lookup, Receiving, Putaway, Picking, Packing, InventoryCount, Transfer];

    /// <summary>Gets the flows that verify and commit steps.</summary>
    public static IReadOnlyList<string> Guided { get; } = [Receiving, Putaway, Picking, Packing, InventoryCount, Transfer];
}
