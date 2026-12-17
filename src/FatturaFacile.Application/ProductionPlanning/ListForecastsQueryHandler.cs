// <copyright file="ListForecastsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="ListForecastsQuery"/>.</summary>
/// <param name="forecasts">The forecasts.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListForecastsQueryHandler(IRepository<ManufacturingDemandForecast> forecasts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListForecastsQuery, GridResult<DemandForecastDto>>
{
    private static readonly GridColumnMap<ManufacturingDemandForecast> Columns = new GridColumnMap<ManufacturingDemandForecast>()
        .Add("id", x => x.Id)
        .Add("mfg_item_id", x => x.ItemId)
        .Add("forecast_date", x => x.ForecastDate)
        .Add("quantity", x => x.Quantity)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<DemandForecastDto>> Handle(ListForecastsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DemandForecastDto>> HandleCoreAsync(ListForecastsQuery request, CancellationToken cancellationToken)
    {
        var selection = forecasts.Query();
        if (!string.IsNullOrWhiteSpace(request.MfgItemId))
        {
            var itemId = Guid.TryParse(request.MfgItemId, out var parsed) ? parsed : Guid.Empty;
            selection = selection.Where(f => f.ItemId == itemId);
        }

        var ordered = selection.OrderBy(f => f.ForecastDate).ThenBy(f => f.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<DemandForecastDto>);
    }
}
