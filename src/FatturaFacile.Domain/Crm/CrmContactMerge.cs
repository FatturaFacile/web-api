// <copyright file="CrmContactMerge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>The history of a contact merge.</summary>
public sealed class CrmContactMerge : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contact that was kept.</summary>
    public Guid SurvivorContactId { get; set; }

    /// <summary>Gets or sets the contact merged into it.</summary>
    public Guid MergedContactId { get; set; }

    /// <summary>Gets or sets the moved references as a JSON map.</summary>
    public string? Repointed { get; set; }

    /// <summary>Gets or sets the references kept on issued documents as a JSON map.</summary>
    public string? Retained { get; set; }

    /// <summary>Gets or sets the fields copied onto the survivor as a JSON list.</summary>
    public string? FilledFields { get; set; }

    /// <summary>Gets or sets the merged contact as it was, as JSON.</summary>
    public string? MergedSnapshot { get; set; }

    /// <summary>Gets or sets the user who merged.</summary>
    public Guid? MergedByUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
