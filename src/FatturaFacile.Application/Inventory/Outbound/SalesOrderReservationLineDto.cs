// <copyright file="SalesOrderReservationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// How a line of a sales order fared in a reservation run.
/// </summary>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="StockItemId">The stock item of the product of the line, or <see langword="null"/> when the product is not stocked.</param>
/// <param name="Sku">The SKU of the stock item, if any.</param>
/// <param name="Quantity">The quantity the line asks for.</param>
/// <param name="Reserved">The quantity the line holds after the run.</param>
/// <param name="ShortQuantity">The quantity that could not be reserved.</param>
public sealed record SalesOrderReservationLineDto(Guid SalesOrderItemId, Guid? StockItemId, string? Sku, decimal Quantity, decimal Reserved, decimal ShortQuantity);
