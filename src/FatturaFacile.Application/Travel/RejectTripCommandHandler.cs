// <copyright file="RejectTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="RejectTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectTripCommandHandler(IRepository<TravelTrip> trips, TravelActors actors, TravelTripPresenter presenter, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<RejectTripCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(RejectTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(RejectTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await trips.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.TripNotFound();
        if (!await actors.CanApproveAsync(trip, cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.Forbidden();
        }

        if (!string.Equals(trip.Status, TravelTripStatuses.Submitted, StringComparison.Ordinal))
        {
            throw TravelErrors.InvalidTransition(trip.Status, TravelTripStatuses.Rejected);
        }

        trip.Status = TravelTripStatuses.Rejected;
        trip.RejectedBy = actors.RequireUserId();
        trip.RejectedAt = clock.GetUtcNow().UtcDateTime;
        trip.RejectionReason = request.Reason!.Trim();
        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
