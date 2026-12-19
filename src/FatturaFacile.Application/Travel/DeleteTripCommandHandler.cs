// <copyright file="DeleteTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="DeleteTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="legs">The legs.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="links">The expense links.</param>
/// <param name="perDiem">The per-diem service.</param>
/// <param name="access">The trip access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteTripCommandHandler(
    IRepository<TravelTrip> trips,
    IRepository<TravelLeg> legs,
    IRepository<TravelMileageClaim> claims,
    IRepository<TravelTripExpense> links,
    TravelPerDiemService perDiem,
    TravelTripAccess access,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTripCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(trip.Status, TravelTripStatuses.Draft, StringComparison.Ordinal))
        {
            throw TravelErrors.OnlyDraftDeletable();
        }

        foreach (var leg in await legs.ListAsync(l => l.TripId == trip.Id, cancellationToken).ConfigureAwait(false))
        {
            legs.Remove(leg);
        }

        foreach (var claim in await claims.ListAsync(c => c.TripId == trip.Id, cancellationToken).ConfigureAwait(false))
        {
            claims.Remove(claim);
        }

        foreach (var link in await links.ListAsync(l => l.TripId == trip.Id, cancellationToken).ConfigureAwait(false))
        {
            links.Remove(link);
        }

        await perDiem.ClearAsync(trip.Id, cancellationToken).ConfigureAwait(false);
        trips.Remove(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
