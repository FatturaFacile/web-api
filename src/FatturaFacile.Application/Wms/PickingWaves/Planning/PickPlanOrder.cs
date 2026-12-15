// <copyright file="PickPlanOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>What one sales order takes from the shelves.</summary>
/// <param name="SalesOrderId">The order.</param>
/// <param name="Supply">The quantities by bin.</param>
public sealed record PickPlanOrder(Guid SalesOrderId, IReadOnlyList<PickSupplyRow> Supply);
