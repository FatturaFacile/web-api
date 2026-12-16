// <copyright file="CartonPackerItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// An order line to spread over cartons.
/// </summary>
/// <param name="Key">The order line.</param>
/// <param name="Sku">The item.</param>
/// <param name="Quantity">The units still to pack.</param>
/// <param name="UnitWeightKg">The weight of one unit.</param>
/// <param name="LengthCm">The length of a unit, null when unknown.</param>
/// <param name="WidthCm">The width of a unit, null when unknown.</param>
/// <param name="HeightCm">The height of a unit, null when unknown.</param>
public sealed record CartonPackerItem(Guid Key, string Sku, decimal Quantity, decimal UnitWeightKg, decimal? LengthCm, decimal? WidthCm, decimal? HeightCm);
