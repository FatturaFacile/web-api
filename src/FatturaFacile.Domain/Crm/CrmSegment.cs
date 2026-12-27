// <copyright file="CrmSegment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A saved filter over contacts (table "crm_segments"); the filter is stored, never its result.</summary>
public sealed class CrmSegment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets what is selected (see <see cref="CrmSegmentEntities"/>).</summary>
    public string Entity { get; set; } = CrmSegmentEntities.Contacts;

    /// <summary>Gets or sets the conditions as a JSON array.</summary>
    public string? Filters { get; set; }

    /// <summary>Gets or sets a value indicating whether the segment is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
