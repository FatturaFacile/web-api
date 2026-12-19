// <copyright file="CreateMileageClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="CreateMileageClaimCommand"/>.</summary>
/// <param name="claims">The mileage claims.</param>
/// <param name="rates">The mileage rates.</param>
/// <param name="access">The trip access.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateMileageClaimCommandHandler(
    IRepository<TravelMileageClaim> claims,
    IRepository<TravelMileageRate> rates,
    TravelTripAccess access,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateMileageClaimCommand, TravelMileageClaimDto>
{
    /// <inheritdoc/>
    public Task<TravelMileageClaimDto> Handle(CreateMileageClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelMileageClaimDto> HandleCoreAsync(CreateMileageClaimCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireWorkingAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var date = request.TravelDate!.Value;
        if (date < trip.StartDate || date > trip.EndDate)
        {
            throw TravelErrors.MileageDateOutsideTrip();
        }

        var vehicle = request.VehicleType!;
        var rate = await FindRateAsync(trip.RateJurisdiction, date.Year, vehicle, cancellationToken).ConfigureAwait(false)
            ?? throw TravelErrors.MileageRateMissing(trip.RateJurisdiction, date.Year);
        if (!string.Equals(rate.Currency, trip.Currency, StringComparison.Ordinal))
        {
            throw TravelErrors.MileageCurrencyMismatch(rate.Currency, trip.Currency);
        }

        var roundTrip = request.RoundTrip ?? false;
        var distance = TravelRules.Money(request.DistanceKm!.Value);
        var claim = new TravelMileageClaim
        {
            TripId = trip.Id,
            TravelDate = date,
            FromLocation = request.FromLocation!.Trim(),
            ToLocation = request.ToLocation!.Trim(),
            VehicleType = vehicle,
            RoundTrip = roundTrip,
            DistanceKm = distance,
            RatePerKm = rate.RatePerKm,
            Currency = rate.Currency,
            Amount = TravelRules.MileageAmount(distance, rate.RatePerKm, roundTrip),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
        };
        await claims.AddAsync(claim, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TravelMileageClaimDto>(claim);
    }

    private async Task<TravelMileageRate?> FindRateAsync(string jurisdiction, int year, string vehicle, CancellationToken cancellationToken)
    {
        var candidates = await rates.ListAsync(r => r.Jurisdiction == jurisdiction && r.VehicleType == vehicle && r.Year <= year, cancellationToken).ConfigureAwait(false);
        return candidates.MaxBy(r => r.Year);
    }
}
