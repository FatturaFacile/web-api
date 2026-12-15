// <copyright file="PickingWaveOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>A sales order of a wave.</summary>
/// <param name="Id">The wave order.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="OrderNumber">The order number.</param>
/// <param name="Customer">The customer.</param>
/// <param name="SequenceNo">The position.</param>
/// <param name="ToteBarcode">The tote.</param>
/// <param name="CartSlotCode">The compartment code.</param>
/// <param name="PickingCartSlotId">The compartment.</param>
/// <param name="Status">The status.</param>
public sealed record PickingWaveOrderDto(Guid Id, Guid SalesOrderId, string OrderNumber, string Customer, int SequenceNo, string ToteBarcode, string? CartSlotCode, Guid? PickingCartSlotId, string Status);
