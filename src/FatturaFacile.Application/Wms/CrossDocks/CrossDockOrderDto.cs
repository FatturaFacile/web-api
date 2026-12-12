// <copyright file="CrossDockOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// A cross-dock order with its lines (Laravel "CrossDockOrderResource").
/// </summary>
public sealed record CrossDockOrderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the reference of the inbound side.</summary>
    public string InboundReference { get; init; } = string.Empty;

    /// <summary>Gets the reference of the outbound side.</summary>
    public string OutboundReference { get; init; } = string.Empty;

    /// <summary>Gets the inbound dock door.</summary>
    public Guid? InboundDoorId { get; init; }

    /// <summary>Gets the outbound dock door.</summary>
    public Guid? OutboundDoorId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the goods are expected.</summary>
    public DateTime? PlannedInboundAt { get; init; }

    /// <summary>Gets when the goods should leave.</summary>
    public DateTime? PlannedOutboundAt { get; init; }

    /// <summary>Gets when the goods arrived.</summary>
    public DateTime? ReceivedAt { get; init; }

    /// <summary>Gets when the goods left.</summary>
    public DateTime? ShippedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the warehouse summary.</summary>
    public WmsRefDto? Warehouse { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<CrossDockLineDto> Lines { get; init; } = [];

    /// <summary>Gets how much of the inbound quantity is matched: "unmatched", "partial" or "matched".</summary>
    public string MatchStatus { get; init; } = string.Empty;

    /// <summary>Gets the ADR assessment.</summary>
    public CrossDockAdrDto? Adr { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
