// <copyright file="PickingWaveShortageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// A line of a simulated wave order that the stock cannot fully supply.
/// </summary>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Sku">The SKU of the stock item.</param>
/// <param name="Quantity">The quantity that is missing (four decimals).</param>
public sealed record PickingWaveShortageDto(Guid SalesOrderItemId, Guid? ProductId, string? Sku, string Quantity);
