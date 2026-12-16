// <copyright file="FinancialSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>A month-end picture of receivables, payables, inventory and cash that the working capital KPIs are computed from. The Laravel table "bi_financial_snapshots".</summary>
public sealed class FinancialSnapshot : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the day of the snapshot, unique in the tenant.</summary>
    public DateOnly SnapshotDate { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the fiscal month.</summary>
    public int FiscalMonth { get; set; }

    /// <summary>Gets or sets the open receivables.</summary>
    public decimal AccountsReceivableBalance { get; set; }

    /// <summary>Gets or sets the overdue part of the receivables.</summary>
    public decimal OverdueReceivablesBalance { get; set; }

    /// <summary>Gets or sets the open payables.</summary>
    public decimal AccountsPayableBalance { get; set; }

    /// <summary>Gets or sets the value of the inventory.</summary>
    public decimal InventoryValuationBalance { get; set; }

    /// <summary>Gets or sets the cash and bank balance.</summary>
    public decimal CashAndBankBalance { get; set; }

    /// <summary>Gets or sets the net working capital (inventory + receivables - payables).</summary>
    public decimal NetWorkingCapital { get; set; }

    /// <summary>Gets or sets the sales on credit of the month.</summary>
    public decimal CreditSalesPeriod { get; set; }

    /// <summary>Gets or sets the purchases on credit of the month.</summary>
    public decimal CreditPurchasesPeriod { get; set; }

    /// <summary>Gets or sets the cost of goods sold of the month.</summary>
    public decimal CogsPeriod { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
