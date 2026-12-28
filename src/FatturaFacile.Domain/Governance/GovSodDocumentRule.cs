// <copyright file="GovSodDocumentRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>
/// Whether the person who prepared a kind of document may also approve or release it
/// (table "gov_sod_document_rules").
/// </summary>
public sealed class GovSodDocumentRule : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the kind of document.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the severity.</summary>
    public string Severity { get; set; } = GovSodSeverities.Block;

    /// <summary>Gets or sets a value indicating whether the rule is checked.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
