// <copyright file="ListCmmsWorkOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="ListCmmsWorkOrdersQuery"/>.</summary>
/// <param name="selection">The work order query.</param>
/// <param name="book">The work order reader.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCmmsWorkOrdersQueryHandler(CmmsWorkOrderSelection selection, CmmsWorkOrderBook book, IGridQuery gridQuery)
    : IRequestHandler<ListCmmsWorkOrdersQuery, GridResult<CmmsWorkOrderSheetDto>>
{
    private static readonly GridColumnMap<MaintenanceWorkOrder> Columns = new GridColumnMap<MaintenanceWorkOrder>()
        .Add("id", x => x.Id)
        .Add("number", x => x.WorkOrderNumber)
        .Add("scheduled_date", x => x.ScheduledDate)
        .Add("priority", x => x.Priority)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<CmmsWorkOrderSheetDto>> Handle(ListCmmsWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CmmsWorkOrderSheetDto>> HandleCoreAsync(ListCmmsWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = await selection.SelectAsync(request.Filters, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(query, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<MaintenanceWorkOrder> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.ListAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
