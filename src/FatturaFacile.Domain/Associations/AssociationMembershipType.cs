// <copyright file="AssociationMembershipType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Membership category ("assoc_membership_types").
/// </summary>
public sealed class AssociationMembershipType : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the unique code within the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the display name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional registry type identifier.</summary>
    public Guid? RegistryTypeId { get; set; }

    /// <summary>Gets or sets the optional default fee plan identifier.</summary>
    public Guid? FeePlanId { get; set; }

    /// <summary>Gets or sets a value indicating whether admission requires a board decision.</summary>
    public bool RequiresBoardDecision { get; set; }

    /// <summary>Gets or sets a value indicating whether this membership type is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the optional description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets a value indicating whether members of this type vote.</summary>
    public bool HasVotingRights { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
