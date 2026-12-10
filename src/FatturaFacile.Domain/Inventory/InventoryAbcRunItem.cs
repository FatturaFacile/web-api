// <copyright file="InventoryAbcRunItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One ranked stock item of an ABC run (table "inventory_abc_run_items").
/// </summary>
/// <param name="inventoryAbcRunId">The run.</param>
/// <param name="stockItemId">The stock item.</param>
/// <param name="rank">The rank, starting at 1.</param>
/// <param name="consumptionValue">The consumption value of the item in the period.</param>
/// <param name="cumulativeShare">The cumulative share of the total consumption, in percent.</param>
/// <param name="abcClass">The class.</param>
public sealed class InventoryAbcRunItem(Guid inventoryAbcRunId, Guid stockItemId, int rank, decimal consumptionValue, decimal cumulativeShare, string abcClass) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the run.
    /// </summary>
    public Guid InventoryAbcRunId { get; } = inventoryAbcRunId;

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the rank.
    /// </summary>
    public int Rank { get; } = rank;

    /// <summary>
    /// Gets the consumption value.
    /// </summary>
    public decimal ConsumptionValue { get; } = consumptionValue;

    /// <summary>
    /// Gets the cumulative share.
    /// </summary>
    public decimal CumulativeShare { get; } = cumulativeShare;

    /// <summary>
    /// Gets the class.
    /// </summary>
    public string AbcClass { get; } = abcClass;

    /// <summary>
    /// Gets the class the item had before the run, if any.
    /// </summary>
    public string? PreviousClass { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the class is a manual override that the run kept.
    /// </summary>
    public bool IsManualOverride { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the item is new (no consumption yet, created inside the period).
    /// </summary>
    public bool IsNewItem { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets how the class came about.
    /// </summary>
    /// <param name="previousClass">The class before the run.</param>
    /// <param name="isManualOverride">Whether the class is a manual override.</param>
    /// <param name="isNewItem">Whether the item is new.</param>
    public void SetOrigin(string? previousClass, bool isManualOverride, bool isNewItem)
    {
        PreviousClass = previousClass;
        IsManualOverride = isManualOverride;
        IsNewItem = isNewItem;
    }
}
