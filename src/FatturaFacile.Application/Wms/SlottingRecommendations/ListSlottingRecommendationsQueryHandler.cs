// <copyright file="ListSlottingRecommendationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Handles <see cref="ListSlottingRecommendationsQuery"/>.
/// </summary>
/// <param name="recommendations">The slotting recommendations.</param>
/// <param name="reader">The recommendation presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSlottingRecommendationsQueryHandler(IRepository<SlottingRecommendation> recommendations, SlottingRecommendationReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListSlottingRecommendationsQuery, GridResult<SlottingRecommendationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SlottingRecommendationDto>> Handle(ListSlottingRecommendationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<SlottingRecommendation> Narrow(IQueryable<SlottingRecommendation> query, ListSlottingRecommendationsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(r => r.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(r => r.Status == status);
        }

        if (!string.IsNullOrEmpty(request.AbcClass))
        {
            var abcClass = request.AbcClass;
            query = query.Where(r => r.AbcClass == abcClass);
        }

        if (Guid.TryParse(request.StockItemId, out var stockItemId))
        {
            query = query.Where(r => r.StockItemId == stockItemId);
        }

        return query;
    }

    private async Task<GridResult<SlottingRecommendationDto>> HandleCoreAsync(ListSlottingRecommendationsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(recommendations.Query(), request).OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, SlottingRecommendationGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<SlottingRecommendationDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<SlottingRecommendationDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
