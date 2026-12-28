// <copyright file="BranchAssignmentViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Reads the assignments of a user of the tenant.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="branches">The branches.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BranchAssignmentViews(
    IRepository<UserBranchAssignment> assignments,
    IRepository<Branch> branches,
    IRepository<TenantMembership> memberships,
    Abstractions.ITenantProvider tenant,
    IMapper mapper)
{
    /// <summary>Refuses a user who is not a member of the tenant.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The user is not a member.</exception>
    public async Task EnsureMemberAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        if (!await memberships.AnyAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false))
        {
            throw MultiBranchErrors.UserNotFound();
        }
    }

    /// <summary>Gets the assignments of a user, the default one first.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assignments.</returns>
    public async Task<IReadOnlyList<BranchAssignmentDto>> ForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var rows = await assignments.ListAsync(a => a.UserId == userId, cancellationToken).ConfigureAwait(false);
        var ids = rows.Where(a => a.BranchId is not null).Select(a => a.BranchId!.Value).ToList();
        var codes = (await branches.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.BranchCode);
        return
        [
            .. rows.OrderByDescending(a => a.IsDefaultBranch).ThenBy(a => a.Id)
                .Select(a => mapper.Map<BranchAssignmentDto>(a) with { BranchCode = a.BranchId is { } id ? codes.GetValueOrDefault(id) : null }),
        ];
    }
}
