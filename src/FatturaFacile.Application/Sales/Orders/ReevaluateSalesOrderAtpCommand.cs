// <copyright file="ReevaluateSalesOrderAtpCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Recalculates the ATP/CTP promise of the open lines of an order ("POST /api/v1/sales-orders/{id}/reevaluate-atp").
/// Inventory tracking is not ported yet and the order lines have no ATP columns, so nothing is stored: the order is returned
/// as it is.
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record ReevaluateSalesOrderAtpCommand(Guid Id) : ICommand<SalesOrderDto>;
