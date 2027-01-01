// <copyright file="DockAppointmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A dock scheduling appointment.</summary>
/// <param name="Id">The id.</param>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="LoadingDockId">The loading dock id.</param>
/// <param name="Dock">The dock.</param>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="Direction">The direction.</param>
/// <param name="AppointmentDate">The appointment date.</param>
/// <param name="ScheduledStartAt">The scheduled start at.</param>
/// <param name="ScheduledEndAt">The scheduled end at.</param>
/// <param name="CalculatedDurationMinutes">The calculated duration minutes.</param>
/// <param name="ReferenceType">The reference type.</param>
/// <param name="ReferenceId">The reference id.</param>
/// <param name="ReferenceNumber">The reference number.</param>
/// <param name="PalletCount">The pallet count.</param>
/// <param name="ParcelCount">The parcel count.</param>
/// <param name="CargoNotes">The cargo notes.</param>
/// <param name="RequiresColdChain">The requires cold chain.</param>
/// <param name="SpecialEquipmentNeeded">The special equipment needed.</param>
/// <param name="AdrItems">The adr items.</param>
/// <param name="Adr">The adr.</param>
/// <param name="CarrierCompanyName">The carrier company name.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="TrailerPlate">The trailer plate.</param>
/// <param name="DriverName">The driver name.</param>
/// <param name="DriverPhone">The driver phone.</param>
/// <param name="DriverEmail">The driver email.</param>
/// <param name="DriverLanguage">The driver language.</param>
/// <param name="Status">The status.</param>
/// <param name="TokenExpiresAt">The token expires at.</param>
/// <param name="QrAccessCode">The qr access code.</param>
/// <param name="Yard">The yard.</param>
/// <param name="BookingLink">The booking link.</param>
public sealed record DockAppointmentDto(
    Guid Id,
    string BookingReference,
    Guid? LoadingDockId,
    DockRefDto? Dock,
    Guid WarehouseId,
    string Direction,
    DateOnly? AppointmentDate,
    DateTime? ScheduledStartAt,
    DateTime? ScheduledEndAt,
    int CalculatedDurationMinutes,
    string ReferenceType,
    Guid? ReferenceId,
    string? ReferenceNumber,
    int PalletCount,
    int ParcelCount,
    string? CargoNotes,
    bool RequiresColdChain,
    IReadOnlyList<string> SpecialEquipmentNeeded,
    IReadOnlyList<DockAdrItem> AdrItems,
    JsonElement Adr,
    string? CarrierCompanyName,
    string? TractorPlate,
    string? TrailerPlate,
    string? DriverName,
    string? DriverPhone,
    string? DriverEmail,
    string DriverLanguage,
    string Status,
    DateTime? TokenExpiresAt,
    string? QrAccessCode,
    DockYardStateDto? Yard,
    DockBookingLinkDto? BookingLink);
