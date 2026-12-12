// <copyright file="IDockAppointmentBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// The fields the dock appointment form shares between its creation and its change.
/// </summary>
public interface IDockAppointmentBody
{
    /// <summary>Gets the carrier name.</summary>
    public Optional<string?> CarrierName { get; }

    /// <summary>Gets the reference.</summary>
    public Optional<string?> Reference { get; }

    /// <summary>Gets the direction.</summary>
    public Optional<string?> Direction { get; }

    /// <summary>Gets the start of the slot.</summary>
    public Optional<DateTime?> StartsAt { get; }

    /// <summary>Gets the end of the slot.</summary>
    public Optional<DateTime?> EndsAt { get; }

    /// <summary>Gets the cross-dock order.</summary>
    public Optional<Guid?> CrossDockOrderId { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
