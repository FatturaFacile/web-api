// <copyright file="AssociationDataAsset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>An asset that holds or processes personal data ("assoc_data_assets").</summary>
public sealed class AssociationDataAsset : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind ("physical", "digital", "human").</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the location.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the confidentiality score 1-4.</summary>
    public int Confidentiality { get; set; }

    /// <summary>Gets or sets the integrity score 1-4.</summary>
    public int Integrity { get; set; }

    /// <summary>Gets or sets the availability score 1-4.</summary>
    public int Availability { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    public string? Owner { get; set; }

    /// <summary>Gets or sets the JSON array of the processing activity families.</summary>
    public string? ActivityFamilyIdsJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
