// <copyright file="AssociationMemberSocialRole.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>An office of the association a person holds over a period.</summary>
public sealed class AssociationMemberSocialRole : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the office.</summary>
    public Guid SocialRoleId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
