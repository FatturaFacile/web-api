// <copyright file="ListMySwapsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ListMySwapsQuery"/>. The employee sees the shifts of a swap, never what they cost the company.</summary>
/// <param name="swaps">The swap requests.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListMySwapsQueryHandler(IRepository<RosterShiftSwapRequest> swaps, RosterActors actors, RosterPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListMySwapsQuery, GridResult<RosterSwapDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RosterSwapDto>> Handle(ListMySwapsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RosterSwapDto>> HandleCoreAsync(ListMySwapsQuery request, CancellationToken cancellationToken)
    {
        var me = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        const string pending = RosterSwapStatuses.PendingPeerAcceptance;
        var query = swaps.Query().Where(x => x.RequesterEmployeeId == me || x.TargetPeerEmployeeId == me || (x.TargetPeerEmployeeId == null && x.Status == pending));
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(x => x.Status == status);
        }

        var ordered = query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RosterListing.Swaps, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var items = result.Page?.Items ?? [];
        var views = (await presenter.SwapsAsync([.. items], includeCost: false, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(swap => views[swap.Id]);
    }
}
