// <copyright file="CrossDockHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The fields of a cross-dock order the user edits.
/// </summary>
/// <param name="InboundReference">The reference of the inbound side.</param>
/// <param name="OutboundReference">The reference of the outbound side.</param>
/// <param name="InboundDoorId">The inbound dock door.</param>
/// <param name="OutboundDoorId">The outbound dock door.</param>
/// <param name="PlannedInboundAt">When the goods are expected.</param>
/// <param name="PlannedOutboundAt">When the goods should leave.</param>
/// <param name="Notes">The notes.</param>
public sealed record CrossDockHeader(
    string InboundReference,
    string OutboundReference,
    Guid? InboundDoorId,
    Guid? OutboundDoorId,
    DateTime? PlannedInboundAt,
    DateTime? PlannedOutboundAt,
    string? Notes);
