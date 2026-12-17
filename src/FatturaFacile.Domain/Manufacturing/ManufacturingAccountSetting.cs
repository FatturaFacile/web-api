// <copyright file="ManufacturingAccountSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The ledger account a company chose for one role of the manufacturing postings.</summary>
public sealed class ManufacturingAccountSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the role.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Gets or sets the account code.</summary>
    public string AccountCode { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
