// <copyright file="RoleAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// Assigns a role to a user, for the whole tenant or limited to one company (table "role_assignments").
/// </summary>
/// <remarks>
/// When a member holds assignments limited to companies and none covering the whole tenant, a request naming another
/// company is refused with 403 "company_access_revoked". The company is a plain column here, not the company query
/// filter, because the rule must see every assignment of the member.
/// </remarks>
public sealed class RoleAssignment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RoleAssignment"/> class.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="roleId">The role.</param>
    /// <param name="companyId">The company the assignment is limited to, or <see langword="null"/> for the whole tenant.</param>
    public RoleAssignment(Guid userId, Guid roleId, Guid? companyId = null)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        if (roleId == Guid.Empty)
        {
            throw new ArgumentException("The role is required.", nameof(roleId));
        }

        UserId = userId;
        RoleId = roleId;
        CompanyId = companyId;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the user.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the role.
    /// </summary>
    public Guid RoleId { get; }

    /// <summary>
    /// Gets the company the assignment is limited to, or <see langword="null"/> for the whole tenant.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
