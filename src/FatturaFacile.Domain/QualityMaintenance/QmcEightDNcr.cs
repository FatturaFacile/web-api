// <copyright file="QmcEightDNcr.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>Link between an 8D report and a non-conformity.</summary>
public sealed class QmcEightDNcr : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the report.</summary>
    public Guid EightDId { get; set; }

    /// <summary>Gets or sets the non-conformity.</summary>
    public Guid NcrId { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
