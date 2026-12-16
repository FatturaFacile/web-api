// <copyright file="PackedUnits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The units of a stock item (and lot) packed for an order.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="LotId">The lot, null when the packer named none.</param>
/// <param name="Quantity">The units.</param>
public sealed record PackedUnits(Guid StockItemId, Guid? LotId, decimal Quantity);
