// <copyright file="MarkAdvancePaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="MarkAdvancePaidCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkAdvancePaidCommandHandler(IRepository<TravelTrip> trips, TravelActors actors, TravelTripPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<MarkAdvancePaidCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(MarkAdvancePaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(MarkAdvancePaidCommand request, CancellationToken cancellationToken)
    {
        var trip = await trips.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.TripNotFound();
        if (!await actors.CanSettleAsync(cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.Forbidden();
        }

        if (trip.Status is not (TravelTripStatuses.Approved or TravelTripStatuses.Completed))
        {
            throw TravelErrors.AdvanceNotPayableNow();
        }

        if (trip.AdvanceAmount <= 0m)
        {
            throw TravelErrors.AdvanceNone();
        }

        if (trip.AdvancePaidAt is not null)
        {
            throw TravelErrors.AdvanceAlreadyPaid();
        }

        trip.AdvancePaidAt = request.PaidAt!.Value;
        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
