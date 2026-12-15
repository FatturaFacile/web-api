// <copyright file="PickSupplyRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>A quantity an order line takes from one bin.</summary>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="BinId">The bin.</param>
/// <param name="LotId">The lot.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record PickSupplyRow(Guid SalesOrderItemId, Guid ProductId, Guid StockItemId, Guid BinId, Guid? LotId, decimal Quantity);
