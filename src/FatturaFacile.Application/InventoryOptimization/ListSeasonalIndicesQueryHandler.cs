// <copyright file="ListSeasonalIndicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list seasonal indices query handler.</summary>
/// <param name="indices">The indices.</param>
public sealed class ListSeasonalIndicesQueryHandler(IRepository<SeasonalIndex> indices) : IRequestHandler<ListSeasonalIndicesQuery, IReadOnlyList<SeasonalIndexDto>>
{
    private const int Limit = 2400;

    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<SeasonalIndexDto>> Handle(ListSeasonalIndicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SeasonalIndexDto>> HandleCoreAsync(ListSeasonalIndicesQuery request, CancellationToken cancellationToken)
    {
        var item = request.StockItemId;
        var warehouse = request.WarehouseId;
        var rows = await indices
            .ListAsync(s => (item == null || s.StockItemId == item) && (warehouse == null || s.WarehouseId == warehouse), cancellationToken)
            .ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.StockItemId).ThenBy(s => s.WarehouseId).ThenBy(s => s.Month).Take(Limit).Select(OptimizationViews.Seasonal)];
    }
}
