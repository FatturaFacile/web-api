// <copyright file="ListPortalOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="ListPortalOrdersQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="orders">The sales order repository.</param>
/// <param name="orderItems">The sales order line repository.</param>
/// <param name="deliveryNotes">The delivery note repository.</param>
/// <param name="gridQuery">The grid query engine.</param>
public sealed class ListPortalOrdersQueryHandler(
    PortalTokenService tokenService,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<DeliveryNote> deliveryNotes,
    IGridQuery gridQuery)
    : IRequestHandler<ListPortalOrdersQuery, GridResult<PortalOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PortalOrderDto>> Handle(ListPortalOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PortalOrderDto>> HandleCoreAsync(ListPortalOrdersQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);

        var query = orders.Query()
            .Where(o => o.ContactId == session.ContactId && o.Status != SalesOrderStatus.Draft)
            .OrderByDescending(o => o.Date)
            .ThenByDescending(o => o.CreatedAt)
            .ThenBy(o => o.Id);

        var result = await gridQuery.ExecuteAsync(
            query,
            PortalOrderListing.Columns,
            request.Grid,
            rows => rows.Select(o => new PortalOrderDto(
                o.Id,
                o.OrderNumber,
                o.Date,
                o.DueDate,
                o.Currency,
                o.TotalNet,
                o.TotalTax,
                o.TotalGross,
                o.Status,
                Items: null,
                Shipments: null)),
            cancellationToken).ConfigureAwait(false);

        if (result.Page is not { } page || page.Items.Count == 0)
        {
            return result;
        }

        var orderIds = page.Items.Select(o => o.Id).ToList();
        var items = await orderItems.ListAsync(item => orderIds.Contains(item.SalesOrderId), cancellationToken).ConfigureAwait(false);
        var notes = await deliveryNotes.ListAsync(
            note => note.SalesOrderId != null && orderIds.Contains(note.SalesOrderId.Value),
            cancellationToken).ConfigureAwait(false);

        var itemsByOrder = items
            .GroupBy(item => item.SalesOrderId)
            .ToDictionary(
                g => g.Key,
                IReadOnlyList<PortalOrderItemDto> (g) => [.. g.OrderBy(x => x.Position).Select(x => new PortalOrderItemDto(x.Id, x.Description, x.Quantity, x.UnitPrice))]);

        var notesByOrder = notes
            .Where(note => note.SalesOrderId.HasValue)
            .GroupBy(note => note.SalesOrderId.GetValueOrDefault())
            .ToDictionary(
                g => g.Key,
                IReadOnlyList<PortalDeliveryNoteDto> (g) => [.. g.OrderByDescending(n => n.Date).ThenByDescending(n => n.CreatedAt).Select(PortalOrderMapper.ToDeliveryNoteDto)]);

        return result.Map(dto => dto with
        {
            Items = itemsByOrder.GetValueOrDefault(dto.Id, []),
            Shipments = notesByOrder.GetValueOrDefault(dto.Id, []),
        });
    }
}
