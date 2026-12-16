// <copyright file="PackingSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// A packing session as the workbench shows it: the order, what is left to pack by line, the parcels and the next order of the
/// wave. The list view carries the head and the parcels only.
/// </summary>
public sealed record PackingSessionDto
{
    /// <summary>Gets the session.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the wave.</summary>
    public Guid? PickingWaveId { get; init; }

    /// <summary>Gets the sales order.</summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>Gets the packing station.</summary>
    public Guid PackingStationId { get; init; }

    /// <summary>Gets the operator.</summary>
    public Guid? OperatorUserId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; init; }

    /// <summary>Gets the number of the delivery note.</summary>
    public string? DeliveryNoteNumber { get; init; }

    /// <summary>Gets when the packing started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when the session was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets what a scan resolved to: "slot", "tote", "wave" or "order"; only on the scan route.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ResolvedVia { get; init; }

    /// <summary>Gets the order.</summary>
    public PackingOrderDto? Order { get; init; }

    /// <summary>Gets the place of the order in its wave.</summary>
    public PackingWaveOrderDto? WaveOrder { get; init; }

    /// <summary>Gets the lines with what is left to pack.</summary>
    public IReadOnlyList<PackingLineDto> Lines { get; init; } = [];

    /// <summary>Gets the packaging types on offer.</summary>
    public IReadOnlyList<PackagingTypeDto> PackagingTypes { get; init; } = [];

    /// <summary>Gets the next order of the wave.</summary>
    public PackingNextOrderDto? NextOrder { get; init; }

    /// <summary>Gets the parcels.</summary>
    public IReadOnlyList<ShipmentParcelDto> Parcels { get; init; } = [];
}
