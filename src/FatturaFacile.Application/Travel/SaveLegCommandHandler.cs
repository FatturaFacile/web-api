// <copyright file="SaveLegCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="SaveLegCommand"/>.</summary>
/// <param name="legs">The legs.</param>
/// <param name="access">The trip access.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveLegCommandHandler(IRepository<TravelLeg> legs, TravelTripAccess access, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveLegCommand, TravelLegDto>
{
    /// <inheritdoc/>
    public Task<TravelLegDto> Handle(SaveLegCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<TravelLegDto> HandleCoreAsync(SaveLegCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireWorkingAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var existing = request.LegId is { } legId
            ? await legs.GetByIdAsync(legId, cancellationToken).ConfigureAwait(false)
            : null;
        if (request.LegId is not null && (existing is null || existing.TripId != trip.Id))
        {
            throw TravelErrors.LegNotFound();
        }

        var currency = request.Currency ?? trip.Currency;
        if (!string.Equals(currency, trip.Currency, StringComparison.Ordinal))
        {
            throw TravelErrors.LegCurrencyMismatch(trip.Currency);
        }

        if (string.Equals(request.LegType, TravelLegTypes.Hotel, StringComparison.Ordinal) && (request.DepartsAt is null || request.ArrivesAt is null))
        {
            throw TravelErrors.LegHotelNeedsDates();
        }

        var leg = existing ?? new TravelLeg { TripId = trip.Id, Sequence = await NextSequenceAsync(trip.Id, cancellationToken).ConfigureAwait(false) };
        leg.LegType = request.LegType!;
        leg.Sequence = request.Sequence ?? leg.Sequence;
        leg.FromLocation = Blank(request.FromLocation);
        leg.ToLocation = request.ToLocation!.Trim();
        leg.DepartsAt = request.DepartsAt;
        leg.ArrivesAt = request.ArrivesAt;
        leg.Provider = Blank(request.Provider);
        leg.BookingReference = Blank(request.BookingReference);
        leg.BookingStatus = request.BookingStatus ?? leg.BookingStatus;
        leg.BookedCost = request.BookedCost is { } cost ? TravelRules.Money(cost) : leg.BookedCost;
        leg.Currency = currency;
        leg.Notes = Blank(request.Notes);

        if (existing is null)
        {
            await legs.AddAsync(leg, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            legs.Update(leg);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TravelLegDto>(leg);
    }

    private async Task<int> NextSequenceAsync(Guid tripId, CancellationToken cancellationToken)
    {
        var existing = await legs.ListAsync(l => l.TripId == tripId, cancellationToken).ConfigureAwait(false);
        return existing.Select(l => l.Sequence).DefaultIfEmpty(0).Max() + 1;
    }
}
