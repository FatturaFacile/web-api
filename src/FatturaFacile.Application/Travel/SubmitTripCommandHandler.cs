// <copyright file="SubmitTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="SubmitTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="access">The trip access.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitTripCommandHandler(IRepository<TravelTrip> trips, TravelTripAccess access, TravelTripPresenter presenter, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitTripCommand, TravelTripDto>
{
    private static readonly string[] OverlappingStatuses =
    [
        TravelTripStatuses.Submitted,
        TravelTripStatuses.Approved,
        TravelTripStatuses.Completed,
        TravelTripStatuses.Reconciled,
    ];

    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(SubmitTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(SubmitTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(trip.Status, TravelTripStatuses.Draft, StringComparison.Ordinal))
        {
            throw TravelErrors.SubmitOnlyDraft();
        }

        if (trip.AdvanceAmount > trip.EstimatedBudget)
        {
            throw TravelErrors.AdvanceExceedsBudget();
        }

        var others = await trips.ListAsync(t => t.UserId == trip.UserId && t.Id != trip.Id && OverlappingStatuses.Contains(t.Status), cancellationToken).ConfigureAwait(false);
        if (others.Any(t => t.StartDate <= trip.EndDate && t.EndDate >= trip.StartDate))
        {
            throw TravelErrors.OverlapsAnother();
        }

        trip.Status = TravelTripStatuses.Submitted;
        trip.SubmittedAt = clock.GetUtcNow().UtcDateTime;
        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
