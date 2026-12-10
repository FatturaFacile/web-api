// <copyright file="InventoryCountLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A line of a count session (table "inventory_count_lines"): the system quantity and unit cost of one bin / item / lot at the
/// snapshot, and what the counters found.
/// </summary>
/// <param name="sessionId">The count session.</param>
/// <param name="warehouseBinId">The bin.</param>
/// <param name="stockItemId">The item.</param>
/// <param name="lotId">The lot, if any.</param>
/// <param name="systemQuantity">The quantity of the system at the snapshot.</param>
/// <param name="unitCost">The unit cost the differences are valued at.</param>
public sealed class InventoryCountLine(Guid sessionId, Guid warehouseBinId, Guid stockItemId, Guid? lotId, decimal systemQuantity, decimal unitCost) : BaseEnterpriseEntity, ITenantEntity
{
    private InventoryCountLine()
        : this(Guid.Empty, Guid.Empty, Guid.Empty, lotId: null, systemQuantity: 0m, unitCost: 0m)
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the count session.
    /// </summary>
    public Guid InventoryCountSessionId { get; } = sessionId;

    /// <summary>
    /// Gets the bin.
    /// </summary>
    public Guid WarehouseBinId { get; } = warehouseBinId;

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the lot, if any.
    /// </summary>
    public Guid? LotId { get; } = lotId;

    /// <summary>
    /// Gets the quantity of the system at the snapshot.
    /// </summary>
    public decimal SystemQuantity { get; } = systemQuantity;

    /// <summary>
    /// Gets the unit cost the differences are valued at.
    /// </summary>
    public decimal UnitCost { get; } = unitCost;

    /// <summary>
    /// Gets the system value at the snapshot.
    /// </summary>
    public decimal SystemValue { get; private set; }

    /// <summary>
    /// Gets the quantity the counters found, once counted.
    /// </summary>
    public decimal? CountedQuantity { get; private set; }

    /// <summary>
    /// Gets the difference between the counted and the system quantity.
    /// </summary>
    public decimal DiscrepancyQuantity { get; private set; }

    /// <summary>
    /// Gets the value of the difference.
    /// </summary>
    public decimal DiscrepancyValuation { get; private set; }

    /// <summary>
    /// Gets the variance in percent, when it is defined.
    /// </summary>
    public decimal? VariancePercentage { get; private set; }

    /// <summary>
    /// Gets the first count of a recounted line, if any.
    /// </summary>
    public decimal? FirstCountedQuantity { get; private set; }

    /// <summary>
    /// Gets the number of recounts of the line.
    /// </summary>
    public int RecountCount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line was sent back for a recount.
    /// </summary>
    public bool RecountRequired { get; private set; }

    /// <summary>
    /// Gets the reason of the recount, if any.
    /// </summary>
    public string? RecountReason { get; private set; }

    /// <summary>
    /// Gets when the recount was requested, if it was.
    /// </summary>
    public DateTime? RecountRequestedAt { get; private set; }

    /// <summary>
    /// Gets the notes of the counter, if any.
    /// </summary>
    public string? CountNotes { get; private set; }

    /// <summary>
    /// Gets the user that counted the line, if any.
    /// </summary>
    public Guid? CountedByUserId { get; private set; }

    /// <summary>
    /// Gets when the line was counted, if it was.
    /// </summary>
    public DateTime? CountedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records what a counter found: the difference with the system quantity and its value at the snapshot unit cost.
    /// </summary>
    /// <param name="countedQuantity">The counted quantity.</param>
    /// <param name="variancePercentage">The variance in percent, or null when it is undefined (nothing in the system).</param>
    /// <param name="userId">The counter.</param>
    /// <param name="at">When the line was counted.</param>
    /// <param name="notes">The notes of the counter.</param>
    public void RecordCount(decimal countedQuantity, decimal? variancePercentage, Guid? userId, DateTime at, string? notes)
    {
        CountedQuantity = countedQuantity;
        DiscrepancyQuantity = countedQuantity - SystemQuantity;
        DiscrepancyValuation = Math.Round(DiscrepancyQuantity * UnitCost, 2, MidpointRounding.AwayFromZero);
        VariancePercentage = variancePercentage;
        CountedByUserId = userId;
        CountedAt = at;
        CountNotes = notes ?? CountNotes;
        RecountRequired = false;
        RecountReason = null;
    }

    /// <summary>
    /// Sends the line back for another count, keeping the first count.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <param name="at">When the recount is requested.</param>
    public void RequestRecount(string reason, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        FirstCountedQuantity ??= CountedQuantity;
        CountedQuantity = null;
        DiscrepancyQuantity = 0m;
        DiscrepancyValuation = 0m;
        VariancePercentage = null;
        CountedByUserId = null;
        CountedAt = null;
        RecountCount++;
        RecountRequired = true;
        RecountReason = reason;
        RecountRequestedAt = at;
    }

    /// <summary>
    /// Sets the value of the system quantity at the snapshot.
    /// </summary>
    /// <param name="systemValue">The value.</param>
    public void SetSystemValue(decimal systemValue) => SystemValue = systemValue;
}
