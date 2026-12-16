// <copyright file="FxCashPoolSweep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The transfer of one participant in a daily sweep, the Laravel table "fxh_cash_pool_sweeps" (model "DailySweepJournalEntry").</summary>
public sealed class FxCashPoolSweep : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the pool.</summary>
    public Guid PoolId { get; set; }

    /// <summary>Gets or sets the participant.</summary>
    public Guid ParticipantId { get; set; }

    /// <summary>Gets or sets the identifier of the run the transfer belongs to.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the day of the sweep.</summary>
    public DateOnly SweepDate { get; set; }

    /// <summary>Gets or sets the status, see <see cref="FxSweepStatuses"/>.</summary>
    public string Status { get; set; } = FxSweepStatuses.Executed;

    /// <summary>Gets or sets the direction, see <see cref="FxSweepDirections"/>.</summary>
    public string Direction { get; set; } = FxSweepDirections.None;

    /// <summary>Gets or sets a value indicating whether the offset is virtual.</summary>
    public bool IsVirtual { get; set; }

    /// <summary>Gets or sets the balance of the participant account before the sweep.</summary>
    public decimal BalanceBefore { get; set; }

    /// <summary>Gets or sets the amount transferred, positive upstream.</summary>
    public decimal TransferAmount { get; set; }

    /// <summary>Gets or sets the balance of the participant account after the sweep.</summary>
    public decimal BalanceAfter { get; set; }

    /// <summary>Gets or sets the rate applied to the intercompany position, in percent.</summary>
    public decimal? AppliedRate { get; set; }

    /// <summary>Gets or sets the safe harbour status of the rate.</summary>
    public string SafeHarbourStatus { get; set; } = FxSafeHarbourStatuses.NotApplicable;

    /// <summary>Assigns the owning tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
