// <copyright file="GetSalesOrderAvailabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="GetSalesOrderAvailabilityQuery"/> (Laravel "SalesOrderStockReservations::availability"). The lines of
/// products without inventory tracking are always available for their open quantity, and that is every line until the
/// products are ported: the answer echoes the warehouse that was named and nothing is ever short.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="items">The order line repository.</param>
public sealed class GetSalesOrderAvailabilityQueryHandler(IRepository<SalesOrder> orders, IRepository<SalesOrderItem> items)
    : IRequestHandler<GetSalesOrderAvailabilityQuery, SalesOrderAvailabilityDto>
{
    /// <inheritdoc/>
    public Task<SalesOrderAvailabilityDto> Handle(GetSalesOrderAvailabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SalesOrderAvailabilityLineDto ToLine(SalesOrderItem line)
    {
        var open = Math.Max(line.OpenQuantity, 0m);
        return new SalesOrderAvailabilityLineDto(
            line.Id,
            line.ProductId,
            line.Description,
            StockRelevant: false,
            Math.Round(line.Quantity, 4, MidpointRounding.AwayFromZero),
            Math.Round(line.QuantityDelivered, 4, MidpointRounding.AwayFromZero),
            open,
            Math.Round(line.QuantityReserved, 4, MidpointRounding.AwayFromZero),
            QuantityAvailable: 0m,
            open,
            Shortage: 0m,
            FullyAvailable: true);
    }

    private async Task<SalesOrderAvailabilityDto> HandleCoreAsync(GetSalesOrderAvailabilityQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), id);
        var lines = await items.ListAsync(i => i.SalesOrderId == id, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<SalesOrderAvailabilityLineDto> result = [.. lines.OrderBy(l => l.Position).ThenBy(l => l.Id).Select(ToLine)];
        return new SalesOrderAvailabilityDto(order.Id, request.WarehouseId.Value, result.All(l => l.FullyAvailable), result);
    }
}
