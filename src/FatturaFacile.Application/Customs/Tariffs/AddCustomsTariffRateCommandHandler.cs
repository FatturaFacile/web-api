// <copyright file="AddCustomsTariffRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="AddCustomsTariffRateCommand"/>.</summary>
/// <param name="store">The grids.</param>
/// <param name="rates">The rate repository.</param>
public sealed class AddCustomsTariffRateCommandHandler(CustomsTariffStore store, IRepository<CustomsTariffGridRate> rates)
    : IRequestHandler<AddCustomsTariffRateCommand, CustomsTariffRateDto>
{
    /// <inheritdoc/>
    public Task<CustomsTariffRateDto> Handle(AddCustomsTariffRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsTariffRateDto> HandleCoreAsync(AddCustomsTariffRateCommand request, CancellationToken cancellationToken)
    {
        var grid = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rate = new CustomsTariffGridRate
        {
            TariffGridId = grid.Id,
            DestinationCountry = request.DestinationCountry.Value,
            MinWeightKg = request.MinWeightKg.Value ?? 0m,
            MaxWeightKg = request.MaxWeightKg.Value,
            MinVolumeM3 = request.MinVolumeM3.Value ?? 0m,
            MaxVolumeM3 = request.MaxVolumeM3.Value,
            Basis = request.Basis.Value!,
            Rate = request.Rate.Value ?? 0m,
            MinimumCharge = request.MinimumCharge.Value ?? 0m,
        };
        await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        return store.Present(rate);
    }
}
