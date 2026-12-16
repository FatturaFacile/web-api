// <copyright file="FxAccountMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The ledger account a company posts a role to, the Laravel table "fxh_account_mappings".</summary>
public sealed class FxAccountMapping : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the posting role, one of <see cref="FxAccountRoles"/>.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Gets or sets the ledger account.</summary>
    public Guid AccountId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
