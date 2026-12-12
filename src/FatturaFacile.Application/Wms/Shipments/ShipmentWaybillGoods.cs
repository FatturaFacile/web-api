// <copyright file="ShipmentWaybillGoods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// A package of a waybill.
/// </summary>
/// <param name="Sscc">The SSCC.</param>
/// <param name="Lpn">The licence plate.</param>
/// <param name="ContainerType">The container type.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="Items">The goods.</param>
public sealed record ShipmentWaybillGoods(string? Sscc, string Lpn, string ContainerType, decimal GrossWeightKg, IReadOnlyList<ShipmentWaybillItem> Items);
