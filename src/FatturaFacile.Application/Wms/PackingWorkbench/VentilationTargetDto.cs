// <copyright file="VentilationTargetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// An order of a wave that still needs units of a scanned item.
/// </summary>
/// <param name="SalesOrderId">The order.</param>
/// <param name="OrderNumber">The number of the order.</param>
/// <param name="ToteBarcode">The tote.</param>
/// <param name="CartSlotCode">The cart compartment.</param>
/// <param name="SalesOrderLineId">The order line.</param>
/// <param name="Remaining">The units still to pack.</param>
public sealed record VentilationTargetDto(Guid SalesOrderId, string OrderNumber, string ToteBarcode, string? CartSlotCode, Guid SalesOrderLineId, decimal Remaining);
