// <copyright file="CompanyMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>The access of a user to one company, with a role and extra permissions (table "company_user").</summary>
/// <remarks>Tenant owners and administrators reach every company without such a row.</remarks>
public sealed class CompanyMember : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the company.</summary>
    public Guid CompanyId { get; set; }

    /// <summary>Gets or sets the user.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the role, one of <see cref="CompanyRoles"/>.</summary>
    public string Role { get; set; } = CompanyRoles.Viewer;

    /// <summary>Gets or sets the permissions granted on top of those of the role.</summary>
    public IReadOnlyList<string> Permissions { get; set; } = [];

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
