// <copyright file="ListDelegationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListDelegationsQuery"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="actors">The actors.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDelegationsQueryHandler(IRepository<LmApprovalDelegation> delegations, LmActors actors, IGridQuery gridQuery, IMapper mapper, TimeProvider clock)
    : IRequestHandler<ListDelegationsQuery, GridResult<LmDelegationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LmDelegationDto>> Handle(ListDelegationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LmDelegationDto>> HandleCoreAsync(ListDelegationsQuery request, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        var query = delegations.Query();
        if (!await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            query = query.Where(x => x.DelegatorUserId == me || x.DelegateUserId == me);
        }

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.ValidFrom).ThenBy(x => x.Id), LmListing.Delegations, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(x => mapper.Map<LmDelegationDto>(x) with { IsActive = LmViews.IsActiveAt(x, today) });
    }
}
