// <copyright file="OutboundOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A sales order of an active wave that is being picked or packed.
/// </summary>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="OrderNumber">The order number.</param>
/// <param name="WaveId">The wave.</param>
/// <param name="WaveNumber">The wave number.</param>
/// <param name="Stage">"pick" or "pack".</param>
/// <param name="Status">The status of the order in the wave.</param>
/// <param name="Since">Since when the order waits.</param>
public sealed record OutboundOrderDto(Guid SalesOrderId, string? OrderNumber, Guid WaveId, string? WaveNumber, string Stage, string Status, DateTime? Since);
