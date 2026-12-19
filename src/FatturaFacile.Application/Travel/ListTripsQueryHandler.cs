// <copyright file="ListTripsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="ListTripsQuery"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTripsQueryHandler(IRepository<TravelTrip> trips, TravelActors actors, TravelTripPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListTripsQuery, GridResult<TravelTripDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TravelTripDto>> Handle(ListTripsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TravelTripDto>> HandleCoreAsync(ListTripsQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var me = actors.RequireUserId();
        var manager = await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        var query = trips.Query();
        if (!manager)
        {
            query = query.Where(x => x.UserId == me);
        }
        else if (request.UserId is { } userId)
        {
            query = query.Where(x => x.UserId == userId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(x => x.Status == status);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(x => x.EndDate >= from);
        }

        if (request.DateTo is { } to)
        {
            query = query.Where(x => x.StartDate <= to);
        }

        if (request.Search?.Trim() is { Length: > 0 } search)
        {
            var needle = search.ToUpperInvariant();
            query = query.Where(x => x.Number.ToUpperInvariant().Contains(needle) || x.DestinationCity.ToUpperInvariant().Contains(needle) || x.Purpose.ToUpperInvariant().Contains(needle));
        }

        var ordered = query.OrderByDescending(x => x.StartDate).ThenByDescending(x => x.Number).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TravelListing.Trips, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var names = result.Page is { } page
            ? await presenter.NamesAsync(page.Items.Select(t => t.UserId), cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, string>();
        return result.Map(trip => presenter.Present(trip, names, detail: false));
    }
}
