// <copyright file="UserBranchAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// Assigns a user to a branch (table "user_branch_assignments"). Once a tenant has any assignment, users without a
/// consolidated role or "can view all branches" see only their assigned branches.
/// </summary>
public sealed class UserBranchAssignment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserBranchAssignment"/> class.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="branchId">The branch, or <see langword="null"/> for an assignment that only grants the view of all branches.</param>
    /// <param name="isDefaultBranch">Whether the branch is the default of the user.</param>
    /// <param name="canViewAllBranches">Whether the user sees every branch.</param>
    public UserBranchAssignment(Guid userId, Guid? branchId, bool isDefaultBranch = false, bool canViewAllBranches = false)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        UserId = userId;
        BranchId = branchId;
        IsDefaultBranch = isDefaultBranch;
        CanViewAllBranches = canViewAllBranches;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the user.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the branch, when the assignment names one.
    /// </summary>
    public Guid? BranchId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the branch is the default of the user.
    /// </summary>
    public bool IsDefaultBranch { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the user sees every branch.
    /// </summary>
    public bool CanViewAllBranches { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Marks or unmarks the branch as the default of the user.
    /// </summary>
    /// <param name="isDefault">Whether the branch is the default.</param>
    public void SetDefault(bool isDefault) => IsDefaultBranch = isDefault;

    /// <summary>
    /// Grants or revokes the view of every branch.
    /// </summary>
    /// <param name="canViewAll">Whether the user sees every branch.</param>
    public void SetViewAllBranches(bool canViewAll) => CanViewAllBranches = canViewAll;
}
