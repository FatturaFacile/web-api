// <copyright file="GetTripQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="GetTripQuery"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetTripQueryHandler(IRepository<TravelTrip> trips, TravelActors actors, TravelTripPresenter presenter)
    : IRequestHandler<GetTripQuery, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(GetTripQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(GetTripQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var trip = await trips.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.TripNotFound();
        if (trip.UserId != actors.RequireUserId() && !await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.Forbidden();
        }

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names, detail: true);
    }
}
