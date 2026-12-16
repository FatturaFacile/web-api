// <copyright file="ListVersionItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="ListVersionItemsQuery"/>.</summary>
/// <param name="store">The versions.</param>
/// <param name="breakdowns">The item summaries.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListVersionItemsQueryHandler(RollupVersionStore store, IRepository<StandardCostItemBreakdown> breakdowns, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListVersionItemsQuery, GridResult<ItemBreakdownDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ItemBreakdownDto>> Handle(ListVersionItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ItemBreakdownDto>> HandleCoreAsync(ListVersionItemsQuery request, CancellationToken cancellationToken)
    {
        _ = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var selection = breakdowns.Query().Where(b => b.RollupVersionId == request.Id);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the only case-insensitive match both providers share.
            var term = request.Search.ToLower();
            selection = selection.Where(b => b.ItemCode.ToLower().Contains(term) || b.ItemName.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        var ordered = selection.OrderByDescending(b => b.LowLevel).ThenByDescending(b => b.TotalStandardUnitCost).ThenBy(b => b.Id);
        var columns = new GridColumnMap<StandardCostItemBreakdown>()
            .Add("item_code", b => b.ItemCode)
            .Add("item_name", b => b.ItemName)
            .Add("low_level", b => b.LowLevel)
            .Add("is_manufactured", b => b.IsManufactured)
            .Add("total_standard_unit_cost", b => b.TotalStandardUnitCost);
        var result = await gridQuery.ExecuteAsync(ordered, columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ItemBreakdownDto>);
    }
}
