// <copyright file="DockYardCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A truck on the yard board.</summary>
/// <param name="AppointmentId">The appointment id.</param>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="TrailerPlate">The trailer plate.</param>
/// <param name="CarrierCompanyName">The carrier company name.</param>
/// <param name="DriverName">The driver name.</param>
/// <param name="DriverPhone">The driver phone.</param>
/// <param name="Status">The status.</param>
/// <param name="WaitingBay">The waiting bay.</param>
/// <param name="Dock">The dock.</param>
/// <param name="PalletCount">The pallet count.</param>
/// <param name="ScheduledStartAt">The scheduled start at.</param>
/// <param name="ScheduledEndAt">The scheduled end at.</param>
/// <param name="GateCheckInAt">The gate check in at.</param>
/// <param name="CalledToDockAt">The called to dock at.</param>
/// <param name="OperationsStartedAt">The operations started at.</param>
/// <param name="ElapsedMinutes">The elapsed minutes.</param>
/// <param name="RemainingGraceMinutes">The remaining grace minutes.</param>
/// <param name="Severity">The severity.</param>
/// <param name="IsCarrierOutOfWindow">The is carrier out of window.</param>
/// <param name="CarrierDelayMinutes">The carrier delay minutes.</param>
/// <param name="LiabilityClassification">The liability classification.</param>
public sealed record DockYardCardDto(
    Guid AppointmentId,
    string BookingReference,
    string? TractorPlate,
    string? TrailerPlate,
    string? CarrierCompanyName,
    string? DriverName,
    string? DriverPhone,
    string Status,
    string? WaitingBay,
    DockRefDto? Dock,
    int PalletCount,
    DateTime? ScheduledStartAt,
    DateTime? ScheduledEndAt,
    DateTime? GateCheckInAt,
    DateTime? CalledToDockAt,
    DateTime? OperationsStartedAt,
    int ElapsedMinutes,
    int RemainingGraceMinutes,
    string Severity,
    bool IsCarrierOutOfWindow,
    int CarrierDelayMinutes,
    string LiabilityClassification);
