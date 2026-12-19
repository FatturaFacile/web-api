// <copyright file="SeedTravelRatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="SeedTravelRatesCommand"/>.</summary>
/// <param name="perDiemRates">The per-diem rates.</param>
/// <param name="mileageRates">The mileage rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedTravelRatesCommandHandler(IRepository<TravelPerDiemRate> perDiemRates, IRepository<TravelMileageRate> mileageRates, TravelActors actors, IUnitOfWork unitOfWork)
    : IRequestHandler<SeedTravelRatesCommand, TravelSeedResultDto>
{
    /// <inheritdoc/>
    public Task<TravelSeedResultDto> Handle(SeedTravelRatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelSeedResultDto> HandleCoreAsync(SeedTravelRatesCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureRateMaintainerAsync(cancellationToken).ConfigureAwait(false);
        var jurisdiction = request.Jurisdiction!;
        var year = request.Year!.Value;

        var perDiemCreated = 0;
        foreach (var row in TravelRateDefaults.PerDiem(jurisdiction, year))
        {
            var scope = row.Scope;
            if (!await perDiemRates.AnyAsync(x => x.Jurisdiction == jurisdiction && x.Year == year && x.Scope == scope && x.Country == null, cancellationToken).ConfigureAwait(false))
            {
                await perDiemRates.AddAsync(row, cancellationToken).ConfigureAwait(false);
                perDiemCreated++;
            }
        }

        var mileageCreated = 0;
        foreach (var row in TravelRateDefaults.Mileage(jurisdiction, year))
        {
            var vehicle = row.VehicleType;
            if (!await mileageRates.AnyAsync(x => x.Jurisdiction == jurisdiction && x.Year == year && x.VehicleType == vehicle, cancellationToken).ConfigureAwait(false))
            {
                await mileageRates.AddAsync(row, cancellationToken).ConfigureAwait(false);
                mileageCreated++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new TravelSeedResultDto(perDiemCreated, mileageCreated);
    }
}
