// <copyright file="ListOrderLedgersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Handles <see cref="ListOrderLedgersQuery"/>.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="source">The production orders.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOrderLedgersQueryHandler(IRepository<ProductionOrderCostLedger> ledgers, IProductionOrderSource source, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListOrderLedgersQuery, GridResult<OrderCostLedgerDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OrderCostLedgerDto>> Handle(ListOrderLedgersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OrderCostLedgerDto>> HandleCoreAsync(ListOrderLedgersQuery request, CancellationToken cancellationToken)
    {
        var selection = ledgers.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(l => l.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the only case-insensitive match both providers share.
            var term = request.Search.ToLower();
            selection = selection.Where(l => l.OrderNumber.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        var ordered = selection.OrderByDescending(l => l.UpdatedAt).ThenByDescending(l => l.Id);
        var columns = new GridColumnMap<ProductionOrderCostLedger>()
            .Add("order_number", l => l.OrderNumber)
            .Add("item_code", l => l.ItemCode)
            .Add("status", l => l.Status)
            .Add("current_wip_balance", l => l.CurrentWipBalance)
            .Add("updated_at", l => l.UpdatedAt);
        var result = await gridQuery.ExecuteAsync(ordered, columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var mapped = result.Map(mapper.Map<OrderCostLedgerDto>);
        if (mapped.Page is not { } page)
        {
            return mapped;
        }

        var orders = await source.ListOrdersAsync([.. page.Items.Select(l => l.ProductionOrderId)], cancellationToken).ConfigureAwait(false);
        var statuses = orders.ToDictionary(o => o.Id, o => o.Status);
        return result.Map(ledger => mapper.Map<OrderCostLedgerDto>(ledger) with { OrderStatus = statuses.GetValueOrDefault(ledger.ProductionOrderId) });
    }
}
