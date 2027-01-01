// <copyright file="DockKioskAppointmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A booking found at the kiosk.</summary>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="TrailerPlate">The trailer plate.</param>
/// <param name="CarrierCompanyName">The carrier company name.</param>
/// <param name="DriverName">The driver name.</param>
/// <param name="ScheduledStartAt">The scheduled start at.</param>
/// <param name="ScheduledEndAt">The scheduled end at.</param>
/// <param name="Dock">The dock.</param>
/// <param name="Status">The status.</param>
/// <param name="CanCheckIn">The can check in.</param>
/// <param name="AlreadyCheckedIn">The already checked in.</param>
/// <param name="IsEarly">The is early.</param>
/// <param name="IsLate">The is late.</param>
/// <param name="DelayMinutes">The delay minutes.</param>
/// <param name="DriverLanguage">The driver language.</param>
public sealed record DockKioskAppointmentDto(
    string BookingReference,
    string? TractorPlate,
    string? TrailerPlate,
    string? CarrierCompanyName,
    string? DriverName,
    DateTime? ScheduledStartAt,
    DateTime? ScheduledEndAt,
    DockPassDockDto? Dock,
    string Status,
    bool CanCheckIn,
    bool AlreadyCheckedIn,
    bool IsEarly,
    bool IsLate,
    int DelayMinutes,
    string DriverLanguage);
