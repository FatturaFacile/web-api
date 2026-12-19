// <copyright file="GetTripReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="GetTripReportQuery"/>.</summary>
/// <param name="legs">The legs.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="access">The trip access.</param>
/// <param name="perDiem">The per-diem service.</param>
/// <param name="reconciliation">The reconciliation service.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetTripReportQueryHandler(
    IRepository<TravelLeg> legs,
    IRepository<TravelMileageClaim> claims,
    TravelTripAccess access,
    TravelPerDiemService perDiem,
    TravelReconciliationService reconciliation,
    TravelTripPresenter presenter)
    : IRequestHandler<GetTripReportQuery, TravelReportDto>
{
    private const decimal Hundred = 100m;

    /// <inheritdoc/>
    public Task<TravelReportDto> Handle(GetTripReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TravelReconciliationDto Freeze(TravelTrip trip, TravelReconciliationDto live)
    {
        var perDiemTotal = trip.ReconciledPerDiemTotal ?? 0m;
        var mileageTotal = trip.ReconciledMileageTotal ?? 0m;
        var expensesTotal = trip.ReconciledExpensesTotal ?? 0m;
        var balance = trip.ReconciledBalance ?? 0m;
        return live with
        {
            PerDiemTotal = perDiemTotal,
            MileageTotal = mileageTotal,
            ExpensesTotal = expensesTotal,
            TotalDue = perDiemTotal + mileageTotal + expensesTotal,
            AdvancePaid = trip.ReconciledAdvanceTotal ?? 0m,
            Balance = balance,
            BalanceAmount = Math.Abs(balance),
            Direction = trip.ReconciledDirection ?? string.Empty,
        };
    }

    private static TravelBudgetDto BudgetOf(TravelTrip trip, IEnumerable<TravelLeg> legs, decimal actual)
    {
        var booked = legs
            .Where(l => !string.Equals(l.BookingStatus, TravelBookingStatuses.Cancelled, StringComparison.Ordinal) && string.Equals(l.Currency, trip.Currency, StringComparison.Ordinal))
            .OrderBy(l => l.Sequence)
            .ToList();
        var byType = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var leg in booked)
        {
            byType[leg.LegType] = byType.GetValueOrDefault(leg.LegType) + leg.BookedCost;
        }

        var estimated = trip.EstimatedBudget;
        return new TravelBudgetDto(
            trip.Currency,
            estimated,
            booked.Sum(l => l.BookedCost),
            byType,
            actual,
            actual - estimated,
            estimated > 0m ? Math.Truncate(actual * Hundred / estimated * Hundred) / Hundred : null,
            actual <= estimated);
    }

    private async Task<TravelReportDto> HandleCoreAsync(GetTripReportQuery request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var frozen = string.Equals(trip.Status, TravelTripStatuses.Reconciled, StringComparison.Ordinal);
        var live = await reconciliation.SummarizeAsync(trip, cancellationToken).ConfigureAwait(false);
        var summary = frozen ? Freeze(trip, live) : live;
        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        var tripLegs = await legs.ListAsync(l => l.TripId == trip.Id, cancellationToken).ConfigureAwait(false);
        var tripClaims = await claims.ListAsync(c => c.TripId == trip.Id, cancellationToken).ConfigureAwait(false);
        var days = await perDiem.ListAsync(trip.Id, cancellationToken).ConfigureAwait(false);
        return new TravelReportDto(presenter.PresentDetail(trip, names, tripLegs, tripClaims, days), BudgetOf(trip, tripLegs, summary.TotalDue), summary, frozen);
    }
}
