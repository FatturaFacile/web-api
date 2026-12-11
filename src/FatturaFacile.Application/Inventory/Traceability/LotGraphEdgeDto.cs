// <copyright file="LotGraphEdgeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// An edge of a genealogy graph.
/// </summary>
/// <param name="Id">The identifier of the edge ("edge-" and its position).</param>
/// <param name="Source">The node the edge leaves.</param>
/// <param name="Target">The node the edge enters.</param>
/// <param name="EventType">The kind of event ("inbound", "transformation", "internal", "serial_assignment").</param>
/// <param name="Label">The label.</param>
/// <param name="Quantity">The quantity involved.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="OccurredAt">The day of the event.</param>
public sealed record LotGraphEdgeDto(string Id, string Source, string Target, string EventType, string Label, decimal? Quantity, string? Uom, string? DocumentNumber, DateOnly? OccurredAt);
