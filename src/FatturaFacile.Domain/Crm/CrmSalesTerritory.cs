// <copyright file="CrmSalesTerritory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A sales territory: the accounts that meet its criteria belong to it.</summary>
public sealed class CrmSalesTerritory : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerUserId { get; set; }

    /// <summary>Gets or sets the criteria (countries, industries, tiers) as a JSON object.</summary>
    public string? Criteria { get; set; }

    /// <summary>Gets or sets the priority; the lowest number wins.</summary>
    public int Priority { get; set; } = 100;

    /// <summary>Gets or sets a value indicating whether the rules assign accounts to it.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
