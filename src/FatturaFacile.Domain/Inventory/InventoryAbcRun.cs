// <copyright file="InventoryAbcRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A stored ABC classification run (table "inventory_abc_runs"): the historical snapshot of the Pareto ranking of the stock items
/// by consumption value over a period. The ranked items are the <see cref="InventoryAbcRunItem"/> rows.
/// </summary>
/// <param name="periodDays">The length of the consumption period in days.</param>
/// <param name="aShare">The cumulative share of the consumption that class A covers (percent).</param>
/// <param name="bShare">The cumulative share of the consumption that classes A and B cover (percent).</param>
/// <param name="periodStart">The start of the period.</param>
/// <param name="periodEnd">The end of the period.</param>
public sealed class InventoryAbcRun(int periodDays, decimal aShare, decimal bShare, DateTime periodStart, DateTime periodEnd) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the run belongs to, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the warehouse the run is limited to, if any.
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the length of the period in days.
    /// </summary>
    public int PeriodDays { get; } = periodDays;

    /// <summary>
    /// Gets the share of class A.
    /// </summary>
    public decimal AShare { get; } = aShare;

    /// <summary>
    /// Gets the share of classes A and B.
    /// </summary>
    public decimal BShare { get; } = bShare;

    /// <summary>
    /// Gets the start of the period.
    /// </summary>
    public DateTime PeriodStart { get; } = periodStart;

    /// <summary>
    /// Gets the end of the period.
    /// </summary>
    public DateTime PeriodEnd { get; } = periodEnd;

    /// <summary>
    /// Gets the total consumption value.
    /// </summary>
    public decimal TotalConsumptionValue { get; private set; }

    /// <summary>
    /// Gets the number of ranked items.
    /// </summary>
    public int ItemCount { get; private set; }

    /// <summary>
    /// Gets the number of class A items.
    /// </summary>
    public int ClassACount { get; private set; }

    /// <summary>
    /// Gets the number of class B items.
    /// </summary>
    public int ClassBCount { get; private set; }

    /// <summary>
    /// Gets the number of class C items.
    /// </summary>
    public int ClassCCount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the classes were applied to the stock items.
    /// </summary>
    public bool Applied { get; private set; }

    /// <summary>
    /// Gets the user that started the run.
    /// </summary>
    public Guid? RunBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Scopes the run to a company and a warehouse.
    /// </summary>
    /// <param name="companyId">The company.</param>
    /// <param name="warehouseId">The warehouse.</param>
    public void Scope(Guid? companyId, Guid? warehouseId)
    {
        CompanyId = companyId;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// Sets the totals of the run.
    /// </summary>
    /// <param name="totalConsumptionValue">The total consumption value.</param>
    /// <param name="classA">The number of class A items.</param>
    /// <param name="classB">The number of class B items.</param>
    /// <param name="classC">The number of class C items.</param>
    /// <param name="applied">Whether the classes were applied.</param>
    /// <param name="runBy">The user that started the run.</param>
    public void SetTotals(decimal totalConsumptionValue, int classA, int classB, int classC, bool applied, Guid? runBy)
    {
        TotalConsumptionValue = totalConsumptionValue;
        ItemCount = classA + classB + classC;
        ClassACount = classA;
        ClassBCount = classB;
        ClassCCount = classC;
        Applied = applied;
        RunBy = runBy;
    }
}
