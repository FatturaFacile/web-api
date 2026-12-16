// <copyright file="PackingNextOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The next order of the wave waiting to be packed.
/// </summary>
/// <param name="WaveOrderId">The wave order.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="OrderNumber">The number of the order.</param>
/// <param name="ToteBarcode">The tote.</param>
/// <param name="CartSlotCode">The cart compartment.</param>
public sealed record PackingNextOrderDto(Guid WaveOrderId, Guid SalesOrderId, string OrderNumber, string ToteBarcode, string? CartSlotCode);
