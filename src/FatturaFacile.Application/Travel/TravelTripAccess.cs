// <copyright file="TravelTripAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Loads a trip for the current user. The employee of the trip and the managers of the company reach it; any other member
/// is refused, and a trip of another company does not exist.
/// </summary>
/// <param name="trips">The trips.</param>
/// <param name="actors">The actors.</param>
public sealed class TravelTripAccess(IRepository<TravelTrip> trips, TravelActors actors)
{
    /// <summary>Loads a trip the current user may see and change.</summary>
    /// <param name="tripId">The identifier of the trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The trip.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The trip does not exist.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The user may not reach the trip.</exception>
    public async Task<TravelTrip> RequireAsync(Guid tripId, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var trip = await trips.GetByIdAsync(tripId, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.TripNotFound();
        var reachable = trip.UserId == actors.RequireUserId() || await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        return reachable ? trip : throw TravelErrors.Forbidden();
    }

    /// <summary>Loads a trip the current user may see and change, and requires it to be one that is being worked on.</summary>
    /// <param name="tripId">The identifier of the trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The trip.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The trip is submitted, rejected or reconciled.</exception>
    public async Task<TravelTrip> RequireWorkingAsync(Guid tripId, CancellationToken cancellationToken)
    {
        var trip = await RequireAsync(tripId, cancellationToken).ConfigureAwait(false);
        return TravelTripStatuses.IsWorking(trip.Status) ? trip : throw TravelErrors.TripNotEditable();
    }
}
