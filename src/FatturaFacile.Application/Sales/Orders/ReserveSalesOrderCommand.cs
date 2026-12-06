// <copyright file="ReserveSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Reserves the stock of the open lines of an order ("POST /api/v1/sales/orders/{id}/reserve"). The stock itself is not
/// ported yet: the order and the warehouse are validated like Laravel does and no reservation is written, which is exactly
/// what Laravel does for lines without inventory tracking (every line until the products are ported).
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record ReserveSalesOrderCommand(Guid Id) : ICommand<SalesOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse to reserve in, which must belong to the tenant (the primary active warehouse when omitted).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
