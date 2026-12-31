// <copyright file="DockAccessPassDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The yard access pass.</summary>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="QrAccessCode">The qr access code.</param>
/// <param name="QrSvg">The qr svg.</param>
/// <param name="QrDataUri">The qr data uri.</param>
/// <param name="Warehouse">The warehouse.</param>
/// <param name="Dock">The dock.</param>
/// <param name="ScheduledStartAt">The scheduled start at.</param>
/// <param name="ScheduledEndAt">The scheduled end at.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="TrailerPlate">The trailer plate.</param>
/// <param name="DriverName">The driver name.</param>
/// <param name="CarrierCompanyName">The carrier company name.</param>
/// <param name="Status">The status.</param>
/// <param name="Instructions">The instructions.</param>
public sealed record DockAccessPassDto(
    string BookingReference,
    string QrAccessCode,
    string QrSvg,
    string QrDataUri,
    DockPortalWarehouseDto Warehouse,
    DockPassDockDto? Dock,
    DateTime? ScheduledStartAt,
    DateTime? ScheduledEndAt,
    string? TractorPlate,
    string? TrailerPlate,
    string? DriverName,
    string? CarrierCompanyName,
    string Status,
    IReadOnlyList<string> Instructions);
