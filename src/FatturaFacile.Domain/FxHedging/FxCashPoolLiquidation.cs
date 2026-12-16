// <copyright file="FxCashPoolLiquidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>A quarterly liquidation of the intercompany interest of a pool, the Laravel table "fxh_cash_pool_liquidations".</summary>
public sealed class FxCashPoolLiquidation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the pool.</summary>
    public Guid PoolId { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the quarter, 1 to 4.</summary>
    public int Quarter { get; set; }

    /// <summary>Gets or sets the first day of the quarter.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the quarter.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the status, see <see cref="FxLiquidationStatuses"/>.</summary>
    public string Status { get; set; } = FxLiquidationStatuses.Posted;

    /// <summary>Gets or sets the total of the interest the pool owes.</summary>
    public decimal TotalCreditInterest { get; set; }

    /// <summary>Gets or sets the total of the interest the participants owe.</summary>
    public decimal TotalDebitInterest { get; set; }

    /// <summary>Gets or sets the number of rates outside the safe harbour.</summary>
    public int SafeHarbourBreaches { get; set; }

    /// <summary>Gets or sets the journal entry of the ledger.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the moment the liquidation was posted.</summary>
    public DateTime? PostedAt { get; set; }

    /// <summary>Assigns the owning tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
