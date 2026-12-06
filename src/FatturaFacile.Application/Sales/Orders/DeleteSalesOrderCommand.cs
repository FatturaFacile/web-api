// <copyright file="DeleteSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Deletes a sales order ("DELETE /api/v1/sales/orders/{id}"); an order with delivered or invoiced quantities cannot be
/// deleted. The number stays used: the series never hands a number out twice.
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record DeleteSalesOrderCommand(Guid Id) : ICommand<bool>;
