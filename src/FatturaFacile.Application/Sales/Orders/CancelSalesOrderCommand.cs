// <copyright file="CancelSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Cancels a sales order and keeps the reason in its notes ("POST /api/v1/sales/orders/{id}/cancel").
/// </summary>
/// <param name="Id">The order identifier.</param>
/// <param name="Reason">The reason of the cancellation.</param>
public sealed record CancelSalesOrderCommand(Guid Id, string? Reason) : ICommand<SalesOrderDto>, ITransactionalRequest;
