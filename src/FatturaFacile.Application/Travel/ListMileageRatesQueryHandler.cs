// <copyright file="ListMileageRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="ListMileageRatesQuery"/>.</summary>
/// <param name="rates">The mileage rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMileageRatesQueryHandler(IRepository<TravelMileageRate> rates, TravelActors actors, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListMileageRatesQuery, GridResult<TravelMileageRateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TravelMileageRateDto>> Handle(ListMileageRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TravelMileageRateDto>> HandleCoreAsync(ListMileageRatesQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var query = rates.Query();
        if (!string.IsNullOrEmpty(request.Jurisdiction))
        {
            var jurisdiction = request.Jurisdiction;
            query = query.Where(x => x.Jurisdiction == jurisdiction);
        }

        if (request.Year is { } year)
        {
            query = query.Where(x => x.Year == year);
        }

        if (!string.IsNullOrEmpty(request.VehicleType))
        {
            var vehicle = request.VehicleType;
            query = query.Where(x => x.VehicleType == vehicle);
        }

        var ordered = query.OrderByDescending(x => x.Year).ThenBy(x => x.Jurisdiction).ThenBy(x => x.VehicleType).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TravelListing.MileageRates, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TravelMileageRateDto>);
    }
}
