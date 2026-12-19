// <copyright file="UpdateTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="UpdateTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="access">The trip access.</param>
/// <param name="perDiem">The per-diem service.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTripCommandHandler(IRepository<TravelTrip> trips, TravelTripAccess access, TravelPerDiemService perDiem, TravelTripPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTripCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(UpdateTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(trip.Status, TravelTripStatuses.Draft, StringComparison.Ordinal))
        {
            throw TravelErrors.OnlyDraftEditable();
        }

        var fields = request.Fields;
        var budget = fields.EstimatedBudget is { } sentBudget ? TravelRules.Money(sentBudget) : trip.EstimatedBudget;
        var advance = fields.AdvanceAmount is { } sentAdvance ? TravelRules.Money(sentAdvance) : trip.AdvanceAmount;
        if (advance > budget)
        {
            throw TravelErrors.AdvanceExceedsBudget();
        }

        var before = (trip.StartDate, trip.EndDate, trip.DepartureTime, trip.ReturnTime, trip.DestinationCountry, trip.RateJurisdiction, trip.Currency);
        trip.Purpose = fields.Purpose!.Trim();
        trip.DestinationCity = fields.DestinationCity!.Trim();
        trip.DestinationCountry = fields.DestinationCountry!.Trim().ToUpperInvariant();
        trip.StartDate = fields.StartDate!.Value;
        trip.EndDate = fields.EndDate!.Value;
        trip.DepartureTime = string.IsNullOrEmpty(fields.DepartureTime) ? null : fields.DepartureTime;
        trip.ReturnTime = string.IsNullOrEmpty(fields.ReturnTime) ? null : fields.ReturnTime;
        trip.Currency = fields.Currency ?? trip.Currency;
        trip.RateJurisdiction = fields.RateJurisdiction ?? trip.RateJurisdiction;
        trip.EstimatedBudget = budget;
        trip.AdvanceAmount = advance;
        var after = (trip.StartDate, trip.EndDate, trip.DepartureTime, trip.ReturnTime, trip.DestinationCountry, trip.RateJurisdiction, trip.Currency);
        if (before != after)
        {
            // The calculated per-diem days depend on these fields: they are calculated again on request.
            await perDiem.ClearAsync(trip.Id, cancellationToken).ConfigureAwait(false);
        }

        trips.Update(trip);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([trip.UserId], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names);
    }
}
