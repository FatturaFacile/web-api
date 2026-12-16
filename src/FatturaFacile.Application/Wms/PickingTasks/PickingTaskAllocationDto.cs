// <copyright file="PickingTaskAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>The share of a batch stop that serves one order line.</summary>
/// <param name="Id">The share.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="PickingWaveOrderId">The order of the wave.</param>
/// <param name="TargetCartSlotId">The compartment.</param>
/// <param name="Quantity">The quantity of the share.</param>
/// <param name="QuantityPicked">The quantity taken for the share.</param>
public sealed record PickingTaskAllocationDto(Guid Id, Guid SalesOrderId, Guid SalesOrderItemId, Guid? PickingWaveOrderId, Guid? TargetCartSlotId, decimal Quantity, decimal QuantityPicked);
