// <copyright file="DockPortalAppointmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The booking as the carrier sees it.</summary>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="Status">The status.</param>
/// <param name="ReferenceType">The reference type.</param>
/// <param name="ReferenceNumber">The reference number.</param>
/// <param name="PalletCount">The pallet count.</param>
/// <param name="ParcelCount">The parcel count.</param>
/// <param name="RequiresColdChain">The requires cold chain.</param>
/// <param name="CalculatedDurationMinutes">The calculated duration minutes.</param>
/// <param name="CarrierCompanyName">The carrier company name.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="TrailerPlate">The trailer plate.</param>
/// <param name="DriverName">The driver name.</param>
/// <param name="DriverPhone">The driver phone.</param>
/// <param name="DriverEmail">The driver email.</param>
/// <param name="DriverLanguage">The driver language.</param>
/// <param name="ScheduledStartAt">The scheduled start at.</param>
/// <param name="ScheduledEndAt">The scheduled end at.</param>
/// <param name="LoadingDockId">The loading dock id.</param>
public sealed record DockPortalAppointmentDto(
    string BookingReference,
    string Status,
    string ReferenceType,
    string? ReferenceNumber,
    int PalletCount,
    int ParcelCount,
    bool RequiresColdChain,
    int CalculatedDurationMinutes,
    string? CarrierCompanyName,
    string? TractorPlate,
    string? TrailerPlate,
    string? DriverName,
    string? DriverPhone,
    string? DriverEmail,
    string DriverLanguage,
    DateTime? ScheduledStartAt,
    DateTime? ScheduledEndAt,
    Guid? LoadingDockId);
