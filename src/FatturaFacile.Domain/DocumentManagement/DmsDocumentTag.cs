// <copyright file="DmsDocumentTag.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>A tag put on a document.</summary>
public sealed class DmsDocumentTag : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the tagged document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the tag.</summary>
    public Guid TagId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
