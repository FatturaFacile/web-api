// <copyright file="RequestedOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// A line of a partial billing request, before validation: only this quantity of the order line is invoiced.
/// </summary>
/// <param name="SalesOrderItemId">The order line (required, must belong to the order).</param>
/// <param name="Quantity">The quantity to invoice (required, greater than zero, at most what is still open on the line).</param>
public sealed record RequestedOrderLine(Guid? SalesOrderItemId, decimal? Quantity);
