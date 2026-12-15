// <copyright file="PickingWaveAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>The share of an order line in a batch stop.</summary>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="Quantity">The share.</param>
/// <param name="QuantityPicked">The quantity taken.</param>
/// <param name="TargetCartSlotId">The compartment.</param>
public sealed record PickingWaveAllocationDto(Guid SalesOrderId, Guid SalesOrderItemId, decimal Quantity, decimal QuantityPicked, Guid? TargetCartSlotId);
