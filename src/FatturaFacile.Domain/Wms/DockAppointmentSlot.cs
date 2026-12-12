// <copyright file="DockAppointmentSlot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The booking details of a dock appointment: who comes, in which direction, when, and why.
/// </summary>
public sealed record DockAppointmentSlot
{
    /// <summary>Gets the carrier name.</summary>
    public required string CarrierName { get; init; }

    /// <summary>Gets the reference of the carrier or the order.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the direction (inbound or outbound).</summary>
    public required string Direction { get; init; }

    /// <summary>Gets the start of the slot.</summary>
    public required DateTime StartsAt { get; init; }

    /// <summary>Gets the end of the slot.</summary>
    public required DateTime EndsAt { get; init; }

    /// <summary>Gets the cross-dock order the slot serves.</summary>
    public Guid? CrossDockOrderId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
