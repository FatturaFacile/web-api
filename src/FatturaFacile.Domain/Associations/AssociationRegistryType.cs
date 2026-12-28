// <copyright file="AssociationRegistryType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A type of the member registry ("assoc_registry_types").
/// </summary>
public sealed class AssociationRegistryType : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Kind of the applicants.</summary>
    public const string CandidateKind = "candidate";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = "custom";

    /// <summary>Gets or sets a value indicating whether the type is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the display order.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
