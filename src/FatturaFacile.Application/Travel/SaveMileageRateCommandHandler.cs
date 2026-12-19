// <copyright file="SaveMileageRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="SaveMileageRateCommand"/>.</summary>
/// <param name="rates">The mileage rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveMileageRateCommandHandler(IRepository<TravelMileageRate> rates, TravelActors actors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveMileageRateCommand, TravelMileageRateDto>
{
    /// <inheritdoc/>
    public Task<TravelMileageRateDto> Handle(SaveMileageRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelMileageRateDto> HandleCoreAsync(SaveMileageRateCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureRateMaintainerAsync(cancellationToken).ConfigureAwait(false);
        var existing = await LoadAsync(request.Id, cancellationToken).ConfigureAwait(false);

        var jurisdiction = request.Jurisdiction!;
        var year = request.Year!.Value;
        var vehicle = request.VehicleType!;
        var ownId = existing?.Id ?? Guid.Empty;
        if (await rates.AnyAsync(x => x.Jurisdiction == jurisdiction && x.Year == year && x.VehicleType == vehicle && x.Id != ownId, cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.MileageRateExists();
        }

        var rate = existing ?? new TravelMileageRate();
        rate.Jurisdiction = jurisdiction;
        rate.Year = year;
        rate.VehicleType = vehicle;
        rate.Currency = request.Currency!;
        rate.RatePerKm = TravelRules.Rate(request.RatePerKm!.Value);
        rate.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        if (existing is null)
        {
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rates.Update(rate);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TravelMileageRateDto>(rate);
    }

    private async Task<TravelMileageRate?> LoadAsync(Guid? id, CancellationToken cancellationToken)
    {
        if (id is not { } value)
        {
            return null;
        }

        var found = await rates.GetByIdAsync(value, cancellationToken).ConfigureAwait(false);
        return found ?? throw TravelErrors.MileageRateNotFound();
    }
}
