// <copyright file="SalesOrderAvailabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The availability to promise of an order ("GET /api/v1/sales/orders/{id}/availability").
/// </summary>
/// <param name="SalesOrderId">The order.</param>
/// <param name="WarehouseId">The warehouse the order was checked against, when one was named.</param>
/// <param name="FullyAvailable">Whether every line can be promised in full.</param>
/// <param name="Lines">The availability of each line.</param>
public sealed record SalesOrderAvailabilityDto(
    Guid SalesOrderId,
    Guid? WarehouseId,
    bool FullyAvailable,
    IReadOnlyList<SalesOrderAvailabilityLineDto> Lines);
