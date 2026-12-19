// <copyright file="ApproveTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="ApproveTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveTripCommandHandler(IRepository<TravelTrip> trips, TravelActors actors, TravelTripPresenter presenter, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ApproveTripCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(ApproveTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(ApproveTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await trips.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.TripNotFound();
        if (!await actors.CanApproveAsync(trip, cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.Forbidden();
        }

        var advance = request.AdvanceAmount is { } sent ? TravelRules.Money(sent) : trip.AdvanceAmount;
        if (advance > trip.EstimatedBudget)
        {
            throw TravelErrors.AdvanceExceedsBudget();
        }

        if (!string.Equals(trip.Status, TravelTripStatuses.Submitted, StringComparison.Ordinal))
        {
            throw TravelErrors.InvalidTransition(trip.Status, TravelTripStatuses.Approved);
        }

        trip.Status = TravelTripStatuses.Approved;
        trip.ApprovedBy = actors.RequireUserId();
        trip.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        trip.AdvanceAmount = advance;
        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
