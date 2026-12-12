// <copyright file="ListWeighbridgeTicketsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Handles <see cref="ListWeighbridgeTicketsQuery"/> (the legacy "WeighbridgeController::tickets").
/// </summary>
/// <param name="tickets">The tickets.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListWeighbridgeTicketsQueryHandler(IRepository<WeighbridgeTicket> tickets, IGridQuery gridQuery)
    : IRequestHandler<ListWeighbridgeTicketsQuery, GridResult<WeighbridgeTicketDto>>
{
    private static readonly GridColumnMap<WeighbridgeTicket> Columns = new GridColumnMap<WeighbridgeTicket>()
        .Add("id", t => t.Id)
        .Add("ticket_number", t => t.TicketNumber)
        .Add("weighbridge_vehicle_id", t => t.VehicleId)
        .Add("direction", t => t.Direction)
        .Add("status", t => t.Status)
        .Add("first_weighed_at", t => t.FirstWeighedAt)
        .Add("net_kg", t => t.NetKg);

    /// <inheritdoc />
    public Task<GridResult<WeighbridgeTicketDto>> Handle(ListWeighbridgeTicketsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WeighbridgeTicketDto>> HandleCoreAsync(ListWeighbridgeTicketsQuery request, CancellationToken cancellationToken)
    {
        var query = tickets.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(t => t.Status == status);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderByDescending(t => t.FirstWeighedAt).ThenBy(t => t.Id), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(WeighbridgeTicketDto.From);
    }
}
