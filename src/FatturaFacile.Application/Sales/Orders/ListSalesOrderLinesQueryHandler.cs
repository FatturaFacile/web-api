// <copyright file="ListSalesOrderLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ListSalesOrderLinesQuery"/>: the lines of the visible orders (not cancelled, not deleted) joined
/// with the header of their order and the name of the customer.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSalesOrderLinesQueryHandler(
    IRepository<SalesOrderItem> items,
    IRepository<SalesOrder> orders,
    IRepository<Contact> contacts,
    IGridQuery gridQuery)
    : IRequestHandler<ListSalesOrderLinesQuery, GridResult<SalesOrderLineDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SalesOrderLineDto>> Handle(ListSalesOrderLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SalesOrderLineDto ToDto(SalesOrderLineRow row, IReadOnlyDictionary<Guid, string> names) =>
        new(
            row.Id,
            row.SalesOrderId,
            row.OrderNumber,
            row.OrderDate,
            names.GetValueOrDefault(row.ContactId, string.Empty),
            row.ProductId,
            row.Description,
            row.Quantity,
            row.QuantityDelivered,
            Math.Round(row.Quantity - row.QuantityDelivered, 4, MidpointRounding.AwayFromZero),
            row.UnitPrice,
            row.TaxRate,
            row.DiscountPercentage,
            row.LineTotal);

    private async Task<GridResult<SalesOrderLineDto>> HandleCoreAsync(ListSalesOrderLinesQuery request, CancellationToken cancellationToken)
    {
        var visibleOrders = orders.Query().Where(o => o.Status != SalesOrderStatus.Cancelled);
        if (request.ContactId is { } contactId)
        {
            visibleOrders = visibleOrders.Where(o => o.ContactId == contactId);
        }

        var lines = items.Query();
        if (request.ProductId is { } productId)
        {
            lines = lines.Where(i => i.ProductId == productId);
        }

        if (request.OpenOnly)
        {
            lines = lines.Where(i => i.QuantityDelivered < i.Quantity);
        }

        var rows =
            from line in lines
            join order in visibleOrders on line.SalesOrderId equals order.Id
            orderby line.CreatedAt descending, line.Id
            select new SalesOrderLineRow
            {
                Id = line.Id,
                SalesOrderId = line.SalesOrderId,
                OrderNumber = order.OrderNumber,
                OrderDate = order.Date,
                ContactId = order.ContactId,
                ProductId = line.ProductId,
                Description = line.Description,
                Quantity = line.Quantity,
                QuantityDelivered = line.QuantityDelivered,
                UnitPrice = line.UnitPrice,
                TaxRate = line.TaxRate,
                DiscountPercentage = line.DiscountPercentage,
                LineTotal = line.LineTotal,
                CreatedAt = line.CreatedAt,
            };

        var result = await gridQuery.ExecuteAsync(rows, SalesOrderLineListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } paged)
        {
            return result.Map(row => ToDto(row, new Dictionary<Guid, string>()));
        }

        var contactIds = paged.Items.Select(row => row.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        return result.Map(row => ToDto(row, names));
    }
}
