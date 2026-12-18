// <copyright file="ListApprovalChainsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListApprovalChainsQuery"/>.</summary>
/// <param name="chains">The chains.</param>
/// <param name="steps">The steps.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListApprovalChainsQueryHandler(IRepository<LmApprovalChain> chains, IRepository<LmApprovalChainStep> steps, IGridQuery gridQuery)
    : IRequestHandler<ListApprovalChainsQuery, GridResult<LmChainDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LmChainDto>> Handle(ListApprovalChainsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LmChainDto>> HandleCoreAsync(ListApprovalChainsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(chains.Query().OrderBy(x => x.LeaveType).ThenBy(x => x.Country).ThenBy(x => x.Id), LmListing.Chains, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        Guid[] ids = [.. (result.Page?.Items ?? []).Select(x => x.Id)];
        var found = await steps.ListAsync(x => ids.Contains(x.ChainId), cancellationToken).ConfigureAwait(false);
        var byChain = found.ToLookup(x => x.ChainId);
        return result.Map(x => LmViews.Chain(x, byChain[x.Id]));
    }
}
