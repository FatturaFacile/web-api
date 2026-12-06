// <copyright file="GenerateSalesOrderReplenishmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Pegs the open shortages of an order to replenishment requests ("POST /api/v1/sales-orders/{id}/generate-replenishment").
/// Inventory, purchasing and manufacturing are not ported: no line is ever short, so no request is created and the order is
/// returned as it is.
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record GenerateSalesOrderReplenishmentCommand(Guid Id) : ICommand<SalesOrderDto>;
