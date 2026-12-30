// <copyright file="SalesOrderAvailabilityLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The availability to promise of one order line.
/// </summary>
/// <param name="SalesOrderItemId">The line identifier.</param>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="StockRelevant">Whether the product has inventory tracking (always <see langword="false"/> until the inventory slice is ported).</param>
/// <param name="QuantityOrdered">The ordered quantity.</param>
/// <param name="QuantityDelivered">The delivered quantity.</param>
/// <param name="QuantityOpen">The quantity still to deliver (the backorder).</param>
/// <param name="QuantityReserved">The quantity reserved for the line.</param>
/// <param name="QuantityAvailable">What the warehouse can still give.</param>
/// <param name="QuantityPromisable">What can be promised: the open quantity for a line without inventory tracking.</param>
/// <param name="Shortage">The open quantity that cannot be promised.</param>
/// <param name="FullyAvailable">Whether the whole open quantity can be promised.</param>
public sealed record SalesOrderAvailabilityLineDto(
    Guid SalesOrderItemId,
    Guid? ProductId,
    string Description,
    bool StockRelevant,
    [property: FixedScaleDecimal(4)] decimal QuantityOrdered,
    [property: FixedScaleDecimal(4)] decimal QuantityDelivered,
    [property: FixedScaleDecimal(4)] decimal QuantityOpen,
    [property: FixedScaleDecimal(4)] decimal QuantityReserved,
    [property: FixedScaleDecimal(4)] decimal QuantityAvailable,
    [property: FixedScaleDecimal(4)] decimal QuantityPromisable,
    [property: FixedScaleDecimal(4)] decimal Shortage,
    bool FullyAvailable);
