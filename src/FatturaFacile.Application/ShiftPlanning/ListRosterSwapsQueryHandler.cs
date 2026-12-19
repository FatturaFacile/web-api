// <copyright file="ListRosterSwapsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Handles <see cref="ListRosterSwapsQuery"/>: the swap inbox. A request waiting for the manager carries its compliance impact, the
/// shifts of both employees as they are and as they would be after the exchange.
/// </summary>
/// <param name="swaps">The swap requests.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="checker">The swap checker.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListRosterSwapsQueryHandler(IRepository<RosterShiftSwapRequest> swaps, RosterPresenter presenter, RosterSwapChecker checker, IGridQuery gridQuery)
    : IRequestHandler<ListRosterSwapsQuery, GridResult<RosterSwapDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RosterSwapDto>> Handle(ListRosterSwapsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RosterSwapDto>> HandleCoreAsync(ListRosterSwapsQuery request, CancellationToken cancellationToken)
    {
        var query = swaps.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(x => x.Status == status);
        }

        var ordered = query.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RosterListing.Swaps, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var items = result.Page?.Items ?? [];
        var views = (await presenter.SwapsAsync([.. items], includeCost: true, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var impacts = new Dictionary<Guid, RosterSwapImpactDto>();
        foreach (var swap in items.Where(s => string.Equals(s.Status, RosterSwapStatuses.PendingManagerApproval, StringComparison.Ordinal)))
        {
            if (await checker.TryLoadAsync(swap, cancellationToken).ConfigureAwait(false) is { } shifts)
            {
                impacts[swap.Id] = await checker.ImpactAsync(swap, shifts, cancellationToken).ConfigureAwait(false);
            }
        }

        return result.Map(swap => impacts.TryGetValue(swap.Id, out var impact) ? views[swap.Id] with { ComplianceImpact = impact } : views[swap.Id]);
    }
}
