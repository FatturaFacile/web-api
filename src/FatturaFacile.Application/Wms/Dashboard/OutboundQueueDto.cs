// <copyright file="OutboundQueueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The outbound queue of the dashboard: what waits to be picked, packed and shipped.
/// </summary>
/// <param name="Totals">The totals.</param>
/// <param name="Orders">The orders being picked or packed, oldest first.</param>
/// <param name="Shipments">The shipments not dispatched yet.</param>
public sealed record OutboundQueueDto(OutboundTotalsDto Totals, IReadOnlyList<OutboundOrderDto> Orders, IReadOnlyList<OutboundShipmentDto> Shipments);
