// <copyright file="ListPlannedOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="ListPlannedOrdersQuery"/>.</summary>
/// <param name="plannedOrders">The planned orders.</param>
/// <param name="reader">The item names.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListPlannedOrdersQueryHandler(IRepository<ManufacturingMrpPlannedOrder> plannedOrders, PlanningItemNames reader, IGridQuery gridQuery)
    : IRequestHandler<ListPlannedOrdersQuery, GridResult<MrpPlannedOrderDto>>
{
    private static readonly GridColumnMap<ManufacturingMrpPlannedOrder> Columns = new GridColumnMap<ManufacturingMrpPlannedOrder>()
        .Add("id", x => x.Id)
        .Add("planned_order_number", x => x.PlannedOrderNumber)
        .Add("mfg_item_id", x => x.ItemId)
        .Add("order_type", x => x.OrderType)
        .Add("status", x => x.Status)
        .Add("quantity", x => x.Quantity)
        .Add("start_date", x => x.StartDate)
        .Add("due_date", x => x.DueDate);

    /// <inheritdoc/>
    public Task<GridResult<MrpPlannedOrderDto>> Handle(ListPlannedOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MrpPlannedOrderDto>> HandleCoreAsync(ListPlannedOrdersQuery request, CancellationToken cancellationToken)
    {
        var selection = plannedOrders.Query();
        if (!string.IsNullOrWhiteSpace(request.MrpRunId))
        {
            var runId = Guid.TryParse(request.MrpRunId, out var parsed) ? parsed : Guid.Empty;
            selection = selection.Where(o => o.MrpRunId == runId);
        }

        if (!string.IsNullOrWhiteSpace(request.OrderType))
        {
            selection = selection.Where(o => o.OrderType == request.OrderType);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            selection = selection.Where(o => o.Status == request.Status);
        }

        var ordered = selection.OrderBy(o => o.DueDate).ThenBy(o => o.PlannedOrderNumber);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new MrpPlannedOrderDto());
        }

        var byId = (await reader.DescribeAsync([.. page.Items], cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return result.Map(o => byId[o.Id]);
    }
}
