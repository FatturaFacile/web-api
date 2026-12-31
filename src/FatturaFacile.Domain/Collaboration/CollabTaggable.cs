// <copyright file="CollabTaggable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Collaboration;

/// <summary>The link of a tag to a record (table "collab_taggables").</summary>
public sealed class CollabTaggable : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the tag.</summary>
    public Guid TagId { get; set; }

    /// <summary>Gets or sets the key of the record type.</summary>
    public string TaggableType { get; set; } = string.Empty;

    /// <summary>Gets or sets the tagged record.</summary>
    public Guid TaggableId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
