// <copyright file="IntercompanyReconciliationBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// One run of the reciprocal reconciliation of a group at a date.
/// </summary>
public sealed class IntercompanyReconciliationBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets the date of the balances.</summary>
    public DateOnly AsOfDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = IntercompanyVocabulary.Open;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
