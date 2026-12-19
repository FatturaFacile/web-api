// <copyright file="ReconcileTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="ReconcileTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="actors">The actors.</param>
/// <param name="perDiem">The per-diem service.</param>
/// <param name="reconciliation">The reconciliation service.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReconcileTripCommandHandler(
    IRepository<TravelTrip> trips,
    TravelActors actors,
    TravelPerDiemService perDiem,
    TravelReconciliationService reconciliation,
    TravelTripPresenter presenter,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReconcileTripCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(ReconcileTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(ReconcileTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await trips.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.TripNotFound();
        if (!await actors.CanSettleAsync(cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.Forbidden();
        }

        if (!string.Equals(trip.Status, TravelTripStatuses.Completed, StringComparison.Ordinal))
        {
            throw TravelErrors.ReconcileOnlyCompleted();
        }

        if ((await perDiem.ListAsync(trip.Id, cancellationToken).ConfigureAwait(false)).Count == 0
            && await perDiem.FindRateAsync(trip, trip.StartDate.Year, cancellationToken).ConfigureAwait(false) is not null)
        {
            _ = await perDiem.CalculateAsync(trip, providedByDay: null, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var summary = await reconciliation.SummarizeAsync(trip, cancellationToken).ConfigureAwait(false);
        if (summary.PendingExpenses > 0)
        {
            throw TravelErrors.PendingExpenses(summary.PendingExpenses);
        }

        trip.Status = TravelTripStatuses.Reconciled;
        trip.ReconciledAt = clock.GetUtcNow().UtcDateTime;
        trip.ReconciledBy = actors.RequireUserId();
        trip.ReconciledExpensesTotal = summary.ExpensesTotal;
        trip.ReconciledPerDiemTotal = summary.PerDiemTotal;
        trip.ReconciledMileageTotal = summary.MileageTotal;
        trip.ReconciledAdvanceTotal = summary.AdvancePaid;
        trip.ReconciledBalance = summary.Balance;
        trip.ReconciledDirection = summary.Direction;
        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
