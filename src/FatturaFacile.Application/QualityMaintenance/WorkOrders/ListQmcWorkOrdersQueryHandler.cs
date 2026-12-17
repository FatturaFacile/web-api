// <copyright file="ListQmcWorkOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Handles <see cref="ListQmcWorkOrdersQuery"/>.</summary>
/// <param name="selection">The selection.</param>
/// <param name="book">The work order book.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListQmcWorkOrdersQueryHandler(QmcWorkOrderSelection selection, QmcWorkOrderBook book, IGridQuery gridQuery)
    : IRequestHandler<ListQmcWorkOrdersQuery, GridResult<QmcWorkOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<QmcWorkOrderDto>> Handle(ListQmcWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<QmcWorkOrderDto>> HandleCoreAsync(ListQmcWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = await selection.QueryAsync(request.Filters, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(query, WorkOrderColumns.Map, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<MaintenanceWorkOrder> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, full: false, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
