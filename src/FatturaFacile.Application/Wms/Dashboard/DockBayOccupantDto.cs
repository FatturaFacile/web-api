// <copyright file="DockBayOccupantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The truck at a door or the next one booked there.
/// </summary>
/// <param name="CarrierName">The carrier.</param>
/// <param name="Reference">The reference of the appointment.</param>
/// <param name="Direction">"inbound" or "outbound".</param>
/// <param name="At">When the truck checked in (current) or is due (next).</param>
public sealed record DockBayOccupantDto(string? CarrierName, string? Reference, string Direction, DateTime At);
