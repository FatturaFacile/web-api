// <copyright file="ListBackordersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ListBackordersQuery"/> (Laravel "SalesOrderFulfillmentController::backorders"): the lines whose delivered
/// quantity is below the ordered one, of the open orders (confirmed up to in fulfillment, on hold included), oldest order
/// first, with the reserved quantity and the open net value.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListBackordersQueryHandler(
    IRepository<SalesOrderItem> items,
    IRepository<SalesOrder> orders,
    IGridQuery gridQuery)
    : IRequestHandler<ListBackordersQuery, GridResult<BackorderLineDto>>
{
    private static readonly string[] OpenStatuses =
    [
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.Approved,
        SalesOrderStatus.OnHold,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.InFulfillment,
    ];

    /// <inheritdoc/>
    public Task<GridResult<BackorderLineDto>> Handle(ListBackordersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static BackorderLineDto ToDto(BackorderLineRow row)
    {
        var open = row.Quantity - row.QuantityDelivered;
        return new BackorderLineDto(
            row.Id,
            row.SalesOrderId,
            row.OrderNumber,
            row.OrderDate,
            row.OrderStatus,
            row.ContactId,
            row.ProductId,
            row.Description,
            Math.Round(row.Quantity, 4, MidpointRounding.AwayFromZero),
            Math.Round(row.QuantityDelivered, 4, MidpointRounding.AwayFromZero),
            Math.Round(open, 4, MidpointRounding.AwayFromZero),
            Math.Round(row.QuantityReserved, 4, MidpointRounding.AwayFromZero),
            row.Quantity > 0 ? DocumentTotalsCalculator.Round(row.LineTotal * open / row.Quantity) : 0m);
    }

    private async Task<GridResult<BackorderLineDto>> HandleCoreAsync(ListBackordersQuery request, CancellationToken cancellationToken)
    {
        var openOrders = orders.Query().Where(o => OpenStatuses.Contains(o.Status));
        if (request.ContactId is { } contactId)
        {
            openOrders = openOrders.Where(o => o.ContactId == contactId);
        }

        var lines = items.Query().Where(i => i.QuantityDelivered < i.Quantity);
        if (request.ProductId is { } productId)
        {
            lines = lines.Where(i => i.ProductId == productId);
        }

        var rows =
            from line in lines
            join order in openOrders on line.SalesOrderId equals order.Id
            orderby order.Date, order.OrderNumber, line.Id
            select new BackorderLineRow
            {
                Id = line.Id,
                SalesOrderId = line.SalesOrderId,
                OrderNumber = order.OrderNumber,
                OrderDate = order.Date,
                OrderStatus = order.Status,
                ContactId = order.ContactId,
                ProductId = line.ProductId,
                Description = line.Description,
                Quantity = line.Quantity,
                QuantityDelivered = line.QuantityDelivered,
                QuantityReserved = line.QuantityReserved,
                LineTotal = line.LineTotal,
            };

        var result = await gridQuery.ExecuteAsync(rows, BackorderListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(ToDto);
    }
}
