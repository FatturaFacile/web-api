// <copyright file="FxCashPoolParticipant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>A subsidiary that takes part in a cash pool with its bank account, the Laravel table "fxh_cash_pool_participants".</summary>
public sealed class FxCashPoolParticipant : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the pool.</summary>
    public Guid PoolId { get; set; }

    /// <summary>Gets or sets the subsidiary company.</summary>
    public Guid SubsidiaryCompanyId { get; set; }

    /// <summary>Gets or sets the bank account of the subsidiary.</summary>
    public Guid SubsidiaryBankAccountId { get; set; }

    /// <summary>Gets or sets the ledger account of the intercompany current account.</summary>
    public Guid? IntercompanyCurrentAccountId { get; set; }

    /// <summary>Gets or sets the jurisdiction of the subsidiary.</summary>
    public string Jurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the lower bound of the target band.</summary>
    public decimal? TargetFloor { get; set; }

    /// <summary>Gets or sets the upper bound of the target band.</summary>
    public decimal? TargetCeiling { get; set; }

    /// <summary>Gets or sets a value indicating whether the participant takes part in the sweeps.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
