// <copyright file="PickPlanShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>The share of one order line in a batch stop.</summary>
/// <param name="SalesOrderId">The order.</param>
/// <param name="SalesOrderItemId">The order line.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="SlotId">The cart compartment.</param>
public sealed record PickPlanShare(Guid SalesOrderId, Guid SalesOrderItemId, decimal Quantity, Guid? SlotId);
