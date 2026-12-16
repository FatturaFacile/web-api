// <copyright file="FxCashPoolScalarEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// A movement of the intercompany current account of a participant, the Laravel table "fxh_cash_pool_scalar_entries". The pool lifecycle only reads
/// the balance; the sweeps write the rows.
/// </summary>
public sealed class FxCashPoolScalarEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the pool.</summary>
    public Guid PoolId { get; set; }

    /// <summary>Gets or sets the participant.</summary>
    public Guid ParticipantId { get; set; }

    /// <summary>Gets or sets the sweep that generated the movement.</summary>
    public Guid? SweepId { get; set; }

    /// <summary>Gets or sets the value date.</summary>
    public DateOnly ValueDate { get; set; }

    /// <summary>Gets or sets the amount of the movement.</summary>
    public decimal MovementAmount { get; set; }

    /// <summary>Gets or sets the balance after the movement; positive when the participant lends to the pool.</summary>
    public decimal BalanceAfter { get; set; }

    /// <summary>Gets or sets the type of entry.</summary>
    public string EntryType { get; set; } = "sweep";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
