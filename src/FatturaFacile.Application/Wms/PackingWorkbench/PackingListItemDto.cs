// <copyright file="PackingListItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A content line of a parcel on the packing list.
/// </summary>
/// <param name="SalesOrderLineId">The order line.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Description">The description of the order line.</param>
/// <param name="LotNumber">The lot.</param>
/// <param name="Quantity">The units.</param>
public sealed record PackingListItemDto(Guid? SalesOrderLineId, string? Sku, string? Description, string? LotNumber, decimal Quantity);
