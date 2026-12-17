// <copyright file="CreateForecastCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="CreateForecastCommand"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateForecastCommandHandler(IRepository<ManufacturingDemandForecast> forecasts, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateForecastCommand, DemandForecastDto>
{
    /// <inheritdoc/>
    public Task<DemandForecastDto> Handle(CreateForecastCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DemandForecastDto> HandleCoreAsync(CreateForecastCommand request, CancellationToken cancellationToken)
    {
        var forecast = new ManufacturingDemandForecast
        {
            ItemId = request.MfgItemId.Value!.Value,
            ForecastDate = request.ForecastDate.Value!.Value,
            Quantity = ProductionAmounts.Quantity(request.Quantity.Value!.Value),
            Notes = request.Notes.Value,
        };
        await forecasts.AddAsync(forecast, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DemandForecastDto>(forecast);
    }
}
