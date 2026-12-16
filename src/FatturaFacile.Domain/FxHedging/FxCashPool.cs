// <copyright file="FxCashPool.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>A group cash pool: the master account of the holding, the pooling technique and the intercompany rate rules, the Laravel table "fxh_cash_pools".</summary>
public sealed class FxCashPool : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the holding company of the group.</summary>
    public Guid GroupHoldingCompanyId { get; set; }

    /// <summary>Gets or sets the pool code, unique per tenant.</summary>
    public string PoolCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the pool.</summary>
    public string PoolName { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency of the pool.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the master (header) bank account.</summary>
    public Guid HeaderMasterAccountId { get; set; }

    /// <summary>Gets or sets the pooling technique, one of <see cref="FxPoolingTypes"/>.</summary>
    public string PoolingType { get; set; } = FxPoolingTypes.PhysicalZeroBalancing;

    /// <summary>Gets or sets the target balance of the participants.</summary>
    public decimal TargetBalanceAmount { get; set; }

    /// <summary>Gets or sets the rule of the lending rate as JSON (reference rate, percent, spread in basis points, floor).</summary>
    public string LendingRateRule { get; set; } = "{}";

    /// <summary>Gets or sets the rule of the borrowing rate as JSON.</summary>
    public string BorrowingRateRule { get; set; } = "{}";

    /// <summary>Gets or sets the day count convention, one of <see cref="FxDayCountConventions"/>.</summary>
    public string DayCountConvention { get; set; } = FxDayCountConventions.Act360;

    /// <summary>Gets or sets the liquidation schedule as JSON.</summary>
    public string? QuarterLiquidationSchedule { get; set; }

    /// <summary>Gets or sets what an activation does with a safe harbour breach, one of <see cref="FxSafeHarbourEnforcements"/>.</summary>
    public string SafeHarbourEnforcement { get; set; } = FxSafeHarbourEnforcements.Warn;

    /// <summary>Gets or sets the status, one of <see cref="FxPoolStatuses"/>.</summary>
    public string Status { get; set; } = FxPoolStatuses.Draft;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
