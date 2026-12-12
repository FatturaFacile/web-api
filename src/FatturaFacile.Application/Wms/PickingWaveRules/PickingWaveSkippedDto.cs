// <copyright file="PickingWaveSkippedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// A sales order a simulated wave leaves out.
/// </summary>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="OrderNumber">The number of the order.</param>
/// <param name="Reason">Why: "max_lines", "max_weight" or "no_stock".</param>
public sealed record PickingWaveSkippedDto(Guid SalesOrderId, string OrderNumber, string Reason);
