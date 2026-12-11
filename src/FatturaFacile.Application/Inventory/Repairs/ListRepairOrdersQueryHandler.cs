// <copyright file="ListRepairOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Handles <see cref="ListRepairOrdersQuery"/> (the legacy "RepairOrderController::index").
/// </summary>
/// <param name="repairs">The repair orders.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListRepairOrdersQueryHandler(IRepository<RepairOrder> repairs, IGridQuery gridQuery)
    : IRequestHandler<ListRepairOrdersQuery, GridResult<RepairOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RepairOrderDto>> Handle(ListRepairOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RepairOrderDto>> HandleCoreAsync(ListRepairOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = repairs.Query();
        if (request.Status is { } status)
        {
            query = query.Where(r => r.Status == status);
        }

        if (request.ContactFilterRequested)
        {
            var contactId = request.ContactId ?? Guid.Empty;
            query = query.Where(r => r.ContactId == contactId);
        }

        if (request.SerialFilterRequested)
        {
            var serialId = request.StockSerialNumberId ?? Guid.Empty;
            query = query.Where(r => r.StockSerialNumberId == serialId);
        }

        var ordered = query.OrderByDescending(r => r.ReceivedAt).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, RepairOrderListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(r => RepairOrderDto.From(r));
    }
}
