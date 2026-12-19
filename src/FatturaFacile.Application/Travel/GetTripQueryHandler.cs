// <copyright file="GetTripQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="GetTripQuery"/>.</summary>
/// <param name="legs">The legs.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="perDiem">The per-diem service.</param>
/// <param name="access">The trip access.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetTripQueryHandler(IRepository<TravelLeg> legs, IRepository<TravelMileageClaim> claims, TravelPerDiemService perDiem, TravelTripAccess access, TravelTripPresenter presenter)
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
        var trip = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        var tripLegs = await legs.ListAsync(l => l.TripId == trip.Id, cancellationToken).ConfigureAwait(false);
        var tripClaims = await claims.ListAsync(c => c.TripId == trip.Id, cancellationToken).ConfigureAwait(false);
        var days = await perDiem.ListAsync(trip.Id, cancellationToken).ConfigureAwait(false);
        return presenter.PresentDetail(trip, names, tripLegs, tripClaims, days);
    }
}
