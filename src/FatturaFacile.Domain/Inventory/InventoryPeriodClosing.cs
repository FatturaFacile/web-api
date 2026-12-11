// <copyright file="InventoryPeriodClosing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The monthly closing of a warehouse (table "inventory_period_closings"): the valuation per item frozen at the period end (the
/// <see cref="InventoryPeriodClosingLine"/> rows), reconciled with the general ledger. A reopened period keeps its row and is closed
/// again with a new version.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="period">The period, in the format "YYYY-MM".</param>
public sealed class InventoryPeriodClosing(Guid warehouseId, string period) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a closed period.
    /// </summary>
    public const string Closed = "closed";

    /// <summary>
    /// The status of a period that was closed and then reopened.
    /// </summary>
    public const string Reopened = "reopened";

    /// <summary>
    /// The length of a period.
    /// </summary>
    public const int PeriodLength = 7;

    /// <summary>
    /// The maximum length of the reason of a reopening.
    /// </summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>
    /// The accounting standard recorded on a closing.
    /// </summary>
    public const string GenericStandard = "generic";

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company of the closing, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the period ("YYYY-MM").
    /// </summary>
    public string Period { get; } = period;

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly PeriodStart { get; private set; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodEnd { get; private set; }

    /// <summary>
    /// Gets the status: "closed" or "reopened".
    /// </summary>
    public string Status { get; private set; } = Closed;

    /// <summary>
    /// Gets the accounting standard the closing was made under.
    /// </summary>
    public string AccountingStandard { get; private set; } = GenericStandard;

    /// <summary>
    /// Gets the number of valued items.
    /// </summary>
    public int ItemsCount { get; private set; }

    /// <summary>
    /// Gets the total quantity.
    /// </summary>
    public decimal TotalQuantity { get; private set; }

    /// <summary>
    /// Gets the total valuation.
    /// </summary>
    public decimal TotalValuation { get; private set; }

    /// <summary>
    /// Gets the balance of the inventory accounts of the ledger at the period end, once reconciled.
    /// </summary>
    public decimal? GlInventoryBalance { get; private set; }

    /// <summary>
    /// Gets the difference posted to the ledger.
    /// </summary>
    public decimal GlAdjustment { get; private set; }

    /// <summary>
    /// Gets the journal entry of the reconciliation, if one was posted.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the version: 1 for the first closing, one more for every closing after a reopening.
    /// </summary>
    public int Version { get; private set; }

    /// <summary>
    /// Gets the user that closed the period.
    /// </summary>
    public Guid? ClosedBy { get; private set; }

    /// <summary>
    /// Gets when the period was closed.
    /// </summary>
    public DateTime? ClosedAt { get; private set; }

    /// <summary>
    /// Gets the user that reopened the period.
    /// </summary>
    public Guid? ReopenedBy { get; private set; }

    /// <summary>
    /// Gets when the period was reopened.
    /// </summary>
    public DateTime? ReopenedAt { get; private set; }

    /// <summary>
    /// Gets the reason of the reopening.
    /// </summary>
    public string? ReopenReason { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the period is closed.
    /// </summary>
    public bool IsClosed => string.Equals(Status, Closed, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Closes (or closes again) the period with a fresh valuation; the ledger figures are reset until the reconciliation.
    /// </summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="figures">The totals of the valuation.</param>
    /// <param name="version">The version of the closing.</param>
    /// <param name="userId">The user.</param>
    /// <param name="at">The time of the closing.</param>
    public void Close(DateOnly start, DateOnly end, InventoryPeriodFigures figures, int version, Guid? userId, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(figures);
        PeriodStart = start;
        PeriodEnd = end;
        Status = Closed;
        AccountingStandard = GenericStandard;
        ItemsCount = figures.ItemsCount;
        TotalQuantity = figures.TotalQuantity;
        TotalValuation = figures.TotalValuation;
        GlInventoryBalance = null;
        GlAdjustment = 0m;
        Version = version;
        ClosedBy = userId;
        ClosedAt = at;
        ReopenedBy = null;
        ReopenedAt = null;
        ReopenReason = null;
    }

    /// <summary>
    /// Records the reconciliation with the ledger.
    /// </summary>
    /// <param name="inventoryBalance">The balance of the inventory accounts at the period end.</param>
    /// <param name="adjustment">The difference posted.</param>
    /// <param name="journalEntryId">The journal entry posted, if any; an earlier one is kept when none is given.</param>
    public void RecordLedger(decimal inventoryBalance, decimal adjustment, Guid? journalEntryId)
    {
        GlInventoryBalance = inventoryBalance;
        GlAdjustment = adjustment;
        JournalEntryId = journalEntryId ?? JournalEntryId;
    }

    /// <summary>
    /// Reopens the period.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="at">The time.</param>
    /// <param name="reason">The reason.</param>
    public void Reopen(Guid? userId, DateTime at, string reason)
    {
        Status = Reopened;
        ReopenedBy = userId;
        ReopenedAt = at;
        ReopenReason = reason;
    }
}
