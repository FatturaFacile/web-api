// <copyright file="UnpackableItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Units of an order line that fit no carton.
/// </summary>
/// <param name="SalesOrderLineId">The order line.</param>
/// <param name="Sku">The item.</param>
/// <param name="Quantity">The units.</param>
/// <param name="Reason">"volume", "weight" or "dimensions".</param>
public sealed record UnpackableItemDto(Guid SalesOrderLineId, string Sku, decimal Quantity, string Reason);
