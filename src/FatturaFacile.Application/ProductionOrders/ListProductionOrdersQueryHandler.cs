// <copyright file="ListProductionOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="ListProductionOrdersQuery"/>.</summary>
/// <param name="orders">The orders.</param>
/// <param name="items">The items.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListProductionOrdersQueryHandler(
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ManufacturingItem> items,
    ProductionOrderReader reader,
    IGridQuery gridQuery) : IRequestHandler<ListProductionOrdersQuery, GridResult<ProductionOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ProductionOrderDto>> Handle(ListProductionOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProductionOrderDto>> HandleCoreAsync(ListProductionOrdersQuery request, CancellationToken cancellationToken)
    {
        var selection = orders.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            selection = selection.Where(o => o.Status == status);
        }

        if (Guid.TryParse(request.MfgItemId, out var itemId))
        {
            selection = selection.Where(o => o.ItemId == itemId);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            var found = await items.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            var ids = found
                .Where(i => i.ItemCode.Contains(term, StringComparison.OrdinalIgnoreCase) || i.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                .Select(i => i.Id)
                .ToList();
            var number = term.ToUpperInvariant();
            selection = selection.Where(o => o.OrderNumber.Contains(number) || ids.Contains(o.ItemId));
        }

        var ordered = selection.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ProductionOrderListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new ProductionOrderDto());
        }

        var byId = (await reader.DescribeAsync([.. page.Items], cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return result.Map(o => byId[o.Id]);
    }
}
