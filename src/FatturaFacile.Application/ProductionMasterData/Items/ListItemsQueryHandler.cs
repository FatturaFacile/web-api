// <copyright file="ListItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Lists the items.</summary>
/// <param name="items">The items.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListItemsQueryHandler(IRepository<ManufacturingItem> items, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListItemsQuery, GridResult<ItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ItemDto>> Handle(ListItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ItemDto>> HandleCoreAsync(ListItemsQuery request, CancellationToken cancellationToken)
    {
        var selection = items.Query();
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
        #pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to LOWER in SQL.
            var term = request.Search.Trim().ToLowerInvariant();
            selection = selection.Where(i => i.ItemCode.ToLower().Contains(term) || i.Name.ToLower().Contains(term));
        #pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        if (!string.IsNullOrEmpty(request.ItemType))
        {
            selection = selection.Where(i => i.ItemType == request.ItemType);
        }

        if (request.Active is { } active)
        {
            selection = selection.Where(i => i.IsActive == active);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderBy(i => i.ItemCode), ItemListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ItemDto>);
    }
}
