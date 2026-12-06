// <copyright file="ConfirmSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Confirms a sales order ("POST /api/v1/sales/orders/{id}/confirm"). Confirming an order that is already confirmed is
/// harmless; an order on hold cannot be confirmed.
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record ConfirmSalesOrderCommand(Guid Id) : ICommand<SalesOrderDto>, ITransactionalRequest;
