// <copyright file="DockBayCurrentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The carrier checked in at a dock door.
/// </summary>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="Reference">The reference of the carrier or the order.</param>
/// <param name="Direction">The direction of the appointment.</param>
/// <param name="Since">When the carrier checked in (the start of the slot when not recorded).</param>
public sealed record DockBayCurrentDto(string? CarrierName, string? Reference, string Direction, DateTime Since);
