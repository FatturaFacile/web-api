// <copyright file="DockDwellRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A dwell time record.</summary>
/// <param name="AppointmentId">The appointment id.</param>
/// <param name="BookingReference">The booking reference.</param>
/// <param name="CarrierCompanyName">The carrier company name.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="ScheduledWindowStart">The scheduled window start.</param>
/// <param name="ScheduledWindowEnd">The scheduled window end.</param>
/// <param name="ActualArrivalAt">The actual arrival at.</param>
/// <param name="CarrierDelayMinutes">The carrier delay minutes.</param>
/// <param name="IsCarrierOutOfWindow">The is carrier out of window.</param>
/// <param name="TotalYardDwellMinutes">The total yard dwell minutes.</param>
/// <param name="WaitingBeforeDockMinutes">The waiting before dock minutes.</param>
/// <param name="ActiveOperationMinutes">The active operation minutes.</param>
/// <param name="GracePeriodMinutes">The grace period minutes.</param>
/// <param name="ExcessDwellMinutes">The excess dwell minutes.</param>
/// <param name="LiabilityClassification">The liability classification.</param>
/// <param name="Milestones">The milestones.</param>
/// <param name="ChainValid">The chain valid.</param>
public sealed record DockDwellRecordDto(
    Guid AppointmentId,
    string BookingReference,
    string? CarrierCompanyName,
    string? TractorPlate,
    DateTime? ScheduledWindowStart,
    DateTime? ScheduledWindowEnd,
    DateTime? ActualArrivalAt,
    int CarrierDelayMinutes,
    bool IsCarrierOutOfWindow,
    int TotalYardDwellMinutes,
    int WaitingBeforeDockMinutes,
    int ActiveOperationMinutes,
    int GracePeriodMinutes,
    int ExcessDwellMinutes,
    string LiabilityClassification,
    IReadOnlyDictionary<string, DateTime?> Milestones,
    bool ChainValid);
