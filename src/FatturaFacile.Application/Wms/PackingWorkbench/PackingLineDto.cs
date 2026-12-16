// <copyright file="PackingLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// An order line with what was picked, what sits in parcels and what is left to pack.
/// </summary>
/// <param name="SalesOrderLineId">The order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Description">The description of the line.</param>
/// <param name="Barcode">The barcode of the item.</param>
/// <param name="Ordered">The units ordered.</param>
/// <param name="Picked">The units available to pack: those picked in a wave, else the open ones.</param>
/// <param name="Packed">The units in parcels.</param>
/// <param name="Remaining">The units left to pack.</param>
/// <param name="UnitWeightKg">The weight of one unit.</param>
public sealed record PackingLineDto(
    Guid SalesOrderLineId,
    Guid ProductId,
    Guid StockItemId,
    string Sku,
    string Description,
    string? Barcode,
    decimal Ordered,
    decimal Picked,
    decimal Packed,
    decimal Remaining,
    decimal UnitWeightKg);
