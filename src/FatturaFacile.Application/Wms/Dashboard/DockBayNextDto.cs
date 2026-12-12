// <copyright file="DockBayNextDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The next carrier booked at a dock door.
/// </summary>
/// <param name="CarrierName">The carrier name.</param>
/// <param name="Reference">The reference of the carrier or the order.</param>
/// <param name="Direction">The direction of the appointment.</param>
/// <param name="StartsAt">The start of the slot.</param>
public sealed record DockBayNextDto(string? CarrierName, string? Reference, string Direction, DateTime StartsAt);
