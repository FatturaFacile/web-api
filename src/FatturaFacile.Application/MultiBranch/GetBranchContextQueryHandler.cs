// <copyright file="GetBranchContextQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="GetBranchContextQuery"/>.</summary>
/// <param name="branches">The branches.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetBranchContextQueryHandler(
    IRepository<Branch> branches,
    IRepository<UserBranchAssignment> assignments,
    ICompanyBranchProvider scope,
    ICurrentUserService currentUser,
    IMapper mapper)
    : IRequestHandler<GetBranchContextQuery, BranchContextDto>
{
    /// <inheritdoc/>
    public Task<BranchContextDto> Handle(GetBranchContextQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BranchContextDto> HandleCoreAsync(GetBranchContextQuery request, CancellationToken cancellationToken)
    {
        var accessible = scope.Branches.AccessibleBranchIds;
        var found = await branches.ListAsync(b => b.IsActive, cancellationToken).ConfigureAwait(false);
        var visible = found
            .Where(b => accessible?.Contains(b.Id) != false)
            .OrderByDescending(b => b.IsHeadquarters)
            .ThenBy(b => b.BranchCode, StringComparer.Ordinal)
            .Select(mapper.Map<BranchContextBranchDto>)
            .ToList();
        var userId = currentUser.UserId;
        var mine = await assignments.ListAsync(a => a.UserId == userId, cancellationToken).ConfigureAwait(false);
        var inUse = mine.Count > 0 || await assignments.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false) > 0;
        return new BranchContextDto(
            visible,
            mine.Where(a => a.IsDefaultBranch).Select(a => a.BranchId).FirstOrDefault(id => id is not null),
            accessible is null || mine.Any(a => a.CanViewAllBranches),
            Guid.TryParse(request.ActiveBranch, out var active) ? active : null,
            inUse);
    }
}
