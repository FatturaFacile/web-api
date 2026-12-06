// <copyright file="BranchScopeResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Default <see cref="IBranchScopeResolver"/>, ported from Laravel "Modules\MultiBranch\Application\Services\ActiveBranchContext".
/// </summary>
/// <remarks>
/// A tenant without any branch assignment does not use the branch scoping. Once it assigns users to branches, the
/// consolidated roles and the users granted "can view all branches" see every branch; any other user sees only the
/// assigned branches. The active branch narrows the data to one branch; an inactive, unknown or inaccessible branch
/// is refused.
/// </remarks>
/// <param name="branchAssignments">The branch assignments (scoped to the active tenant).</param>
/// <param name="branches">The branches.</param>
public sealed class BranchScopeResolver(IRepository<UserBranchAssignment> branchAssignments, IRepository<Branch> branches) : IBranchScopeResolver
{
    /// <inheritdoc/>
    public Task<BranchScope> ResolveAsync(Guid userId, string role, string? requestedBranchId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(role);
        return ResolveCoreAsync(userId, role, requestedBranchId, cancellationToken);
    }

    private async Task<BranchScope> ResolveCoreAsync(Guid userId, string role, string? requestedBranchId, CancellationToken cancellationToken)
    {
        var raw = requestedBranchId?.Trim();
        var requested = string.IsNullOrEmpty(raw) || string.Equals(raw, "all", StringComparison.OrdinalIgnoreCase) ? null : raw;

        var everyone = await branchAssignments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var mine = everyone.Where(a => a.UserId == userId).ToList();
        var allBranches = everyone.Count == 0
            || mine.Exists(a => a.CanViewAllBranches)
            || TenantRoles.ConsolidatedBranchRoles.Contains(role, StringComparer.Ordinal);
        var assigned = mine.Where(a => a.BranchId is not null).Select(a => a.BranchId!.Value).Distinct().ToList();
        var defaultAssigned = mine.Find(a => a.IsDefaultBranch && a.BranchId is not null)?.BranchId
            ?? (assigned.Count == 1 ? assigned[0] : null);
        IReadOnlyList<Guid>? accessible = allBranches ? null : assigned.AsReadOnly();

        if (requested is null)
        {
            return new BranchScope(accessible, accessible, defaultAssigned);
        }

        var branchId = await EnsureActiveBranchAsync(requested, cancellationToken).ConfigureAwait(false);
        return accessible?.Contains(branchId) == false
            ? throw new ForbiddenAccessException(AccessCodes.ActiveBranchForbidden, "You cannot work on this branch.", RequestContextValues.Parameter("branch_id", branchId))
            : new BranchScope([branchId], accessible, branchId);
    }

    private async Task<Guid> EnsureActiveBranchAsync(string requested, CancellationToken cancellationToken)
    {
        var exists = Guid.TryParse(requested, out var branchId)
            && await branches.AnyAsync(b => b.Id == branchId && b.IsActive, cancellationToken).ConfigureAwait(false);
        return exists
            ? branchId
            : throw new EntityNotFoundException(AccessCodes.ActiveBranchNotFound, "The active branch was not found.", RequestContextValues.Parameter("branch_id", requested));
    }
}
