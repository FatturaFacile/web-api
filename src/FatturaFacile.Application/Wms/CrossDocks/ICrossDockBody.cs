// <copyright file="ICrossDockBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The fields shared by creating and changing a cross-dock order (Laravel "CrossDockOrderRequest").
/// </summary>
public interface ICrossDockBody
{
    /// <summary>Gets the reference of the inbound side.</summary>
    public Optional<string?> InboundReference { get; }

    /// <summary>Gets the reference of the outbound side.</summary>
    public Optional<string?> OutboundReference { get; }

    /// <summary>Gets the inbound dock door.</summary>
    public Optional<Guid?> InboundDoorId { get; }

    /// <summary>Gets the outbound dock door.</summary>
    public Optional<Guid?> OutboundDoorId { get; }

    /// <summary>Gets when the goods are expected.</summary>
    public Optional<DateTime?> PlannedInboundAt { get; }

    /// <summary>Gets when the goods should leave.</summary>
    public Optional<DateTime?> PlannedOutboundAt { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }

    /// <summary>Gets the lines.</summary>
    public Optional<IReadOnlyList<CrossDockLineInput>?> Lines { get; }
}
