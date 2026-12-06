// <copyright file="GetSalesOrderAvailabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Gets the availability to promise of the lines of an order ("GET /api/v1/sales/orders/{id}/availability"). A warehouse that
/// is named must belong to the tenant (422 otherwise). Inventory tracking is not ported yet: every line counts as a line
/// without inventory tracking, always available for its open quantity.
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record GetSalesOrderAvailabilityQuery(Guid Id) : IQuery<SalesOrderAvailabilityDto>
{
    /// <summary>
    /// Gets the warehouse to check against (echoed in the answer), which must belong to the tenant.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
