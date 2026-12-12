// <copyright file="ShipmentWaybillItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Goods of a waybill line.
/// </summary>
/// <param name="Sku">The article code.</param>
/// <param name="Name">The article name.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record ShipmentWaybillItem(string? Sku, string? Name, decimal Quantity);
