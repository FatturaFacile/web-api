// <copyright file="WithdrawTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="WithdrawTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="access">The trip access.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class WithdrawTripCommandHandler(IRepository<TravelTrip> trips, TravelTripAccess access, TravelTripPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<WithdrawTripCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(WithdrawTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(WithdrawTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(trip.Status, TravelTripStatuses.Submitted, StringComparison.Ordinal))
        {
            throw TravelErrors.InvalidTransition(trip.Status, TravelTripStatuses.Draft);
        }

        trip.Status = TravelTripStatuses.Draft;
        trip.SubmittedAt = null;
        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
