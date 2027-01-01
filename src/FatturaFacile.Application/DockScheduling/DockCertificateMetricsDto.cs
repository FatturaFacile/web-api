// <copyright file="DockCertificateMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The figures of a certificate.</summary>
/// <param name="ScheduledWindowStart">The scheduled window start.</param>
/// <param name="ScheduledWindowEnd">The scheduled window end.</param>
/// <param name="ActualArrivalAt">The actual arrival at.</param>
/// <param name="CarrierDelayMinutes">The carrier delay minutes.</param>
/// <param name="IsCarrierOutOfWindow">The is carrier out of window.</param>
/// <param name="TotalYardDwellMinutes">The total yard dwell minutes.</param>
/// <param name="WaitingBeforeDockMinutes">The waiting before dock minutes.</param>
/// <param name="ActiveOperationMinutes">The active operation minutes.</param>
/// <param name="ExcessDwellMinutes">The excess dwell minutes.</param>
public sealed record DockCertificateMetricsDto(
    DateTime? ScheduledWindowStart,
    DateTime? ScheduledWindowEnd,
    DateTime? ActualArrivalAt,
    int CarrierDelayMinutes,
    bool IsCarrierOutOfWindow,
    int TotalYardDwellMinutes,
    int WaitingBeforeDockMinutes,
    int ActiveOperationMinutes,
    int ExcessDwellMinutes);
