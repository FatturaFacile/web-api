// <copyright file="InventoryLandedCostStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The vocabulary of the landed cost documents: statuses, cost types and allocation keys (Laravel "LandedCostStatus", "LandedCostType" and "LandedCostAllocationKey").
/// </summary>
public static class InventoryLandedCostStatuses
{
    /// <summary>The status of a document that is not applied yet.</summary>
    public const string Draft = "draft";

    /// <summary>The status of a document whose cost is on the layers.</summary>
    public const string Applied = "applied";

    /// <summary>The status of an applied document that a reversal undid.</summary>
    public const string Reversed = "reversed";

    /// <summary>The allocation key that follows the value of the receipt layers.</summary>
    public const string KeyValue = "value";

    /// <summary>The allocation key that follows the weight of the received items.</summary>
    public const string KeyWeight = "weight";

    /// <summary>The allocation key that follows the volume of the received items.</summary>
    public const string KeyVolume = "volume";

    /// <summary>The allocation key that follows the received quantity.</summary>
    public const string KeyQuantity = "quantity";

    /// <summary>Gets the statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Draft, Applied, Reversed];

    /// <summary>Gets the cost types.</summary>
    public static IReadOnlyList<string> CostTypes { get; } = ["freight", "customs_duty", "insurance", "brokerage", "other"];

    /// <summary>Gets the allocation keys.</summary>
    public static IReadOnlyList<string> AllocationKeys { get; } = [KeyValue, KeyWeight, KeyVolume, KeyQuantity];
}
