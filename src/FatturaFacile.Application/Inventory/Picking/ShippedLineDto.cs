// <copyright file="ShippedLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// A sales order line delivered by the shipment of a pick list.
/// </summary>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity delivered.</param>
public sealed record ShippedLineDto(Guid SalesOrderItemId, Guid? ProductId, decimal Quantity);
