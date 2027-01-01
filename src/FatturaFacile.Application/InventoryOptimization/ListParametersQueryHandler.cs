// <copyright file="ListParametersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list parameters query handler.</summary>
/// <param name="latest">The latest.</param>
/// <param name="names">The names.</param>
public sealed class ListParametersQueryHandler(LatestCalculations latest, WarehouseNames names)
    : IRequestHandler<ListParametersQuery, GridPagedResult<ParameterDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<GridPagedResult<ParameterDto>> Handle(ListParametersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<ParameterDto>> HandleCoreAsync(ListParametersQuery request, CancellationToken cancellationToken)
    {
        var rows = await latest.LoadAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false);
        var warehouses = await names.LoadAsync(cancellationToken).ConfigureAwait(false);
        var belowOnly = request.ReorderStatus is null ? (bool?)null : string.Equals(request.ReorderStatus, "below_rop", StringComparison.Ordinal);
        var filtered = rows
            .Where(r => request.Quadrant is null || string.Equals(r.CombinedQuadrant, request.Quadrant, StringComparison.Ordinal))
            .Where(r => request.SuggestedAction is null || string.Equals(r.SuggestedAction, request.SuggestedAction, StringComparison.Ordinal))
            .Where(r => belowOnly is null || r.IsBelowReorderPoint() == belowOnly)
            .Where(r => OptimizationViews.Matches(r.ItemSku, r.ItemName, request.Search))
            .OrderByDescending(r => r.IsBelowReorderPoint())
            .ThenBy(r => r.CombinedQuadrant, StringComparer.Ordinal)
            .ThenBy(r => r.Id)
            .Select(r => OptimizationViews.Parameter(r, warehouses))
            .ToList();
        return OptimizationPaging.Of<ParameterDto>(filtered, request.Page, request.PerPage);
    }
}
