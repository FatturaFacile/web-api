// <copyright file="ListMatrixItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list matrix items query handler.</summary>
/// <param name="reader">The reader.</param>
/// <param name="names">The names.</param>
public sealed class ListMatrixItemsQueryHandler(ClassificationReader reader, WarehouseNames names)
    : IRequestHandler<ListMatrixItemsQuery, GridPagedResult<ClassificationDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<GridPagedResult<ClassificationDto>> Handle(ListMatrixItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<ClassificationDto>> HandleCoreAsync(ListMatrixItemsQuery request, CancellationToken cancellationToken)
    {
        var rows = await reader.LatestAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false);
        var warehouses = await names.LoadAsync(cancellationToken).ConfigureAwait(false);
        var filtered = rows
            .Where(r => request.Quadrant is null || string.Equals(r.CombinedQuadrant, request.Quadrant, StringComparison.Ordinal))
            .Where(r => OptimizationViews.Matches(r.ItemSku, r.ItemName, request.Search))
            .OrderBy(r => r.CombinedQuadrant, StringComparer.Ordinal)
            .ThenByDescending(r => r.MetricValue)
            .ThenBy(r => r.Id)
            .Select(r => OptimizationViews.Classification(r, warehouses))
            .ToList();
        return OptimizationPaging.Of<ClassificationDto>(filtered, request.Page, request.PerPage);
    }
}
