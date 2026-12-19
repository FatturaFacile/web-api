// <copyright file="CompleteTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="CompleteTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="access">The trip access.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteTripCommandHandler(IRepository<TravelTrip> trips, TravelTripAccess access, TravelTripPresenter presenter, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<CompleteTripCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(CompleteTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(CompleteTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        if (string.Equals(trip.Status, TravelTripStatuses.Approved, StringComparison.Ordinal) && trip.StartDate > DateOnly.FromDateTime(now))
        {
            throw TravelErrors.NotStarted();
        }

        if (!string.Equals(trip.Status, TravelTripStatuses.Approved, StringComparison.Ordinal))
        {
            throw TravelErrors.InvalidTransition(trip.Status, TravelTripStatuses.Completed);
        }

        trip.Status = TravelTripStatuses.Completed;
        trip.CompletedAt = now;
        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
