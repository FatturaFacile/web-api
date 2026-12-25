// <copyright file="IntercompanyRunWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// The guided workflow state of a consolidation run, with an optimistic version. A run without a row is a draft at version 1.
/// </summary>
public sealed class IntercompanyRunWorkflow : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the status: draft, calculating, review, locked or posted.</summary>
    public string Status { get; set; } = IntercompanyVocabulary.Draft;

    /// <summary>Gets or sets the version, raised by every transition.</summary>
    public int Version { get; set; } = 1;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
