// <copyright file="DwellMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The dwell time figures and the liability of a truck visit (Art. 6-bis D.Lgs. 286/2005).</summary>
/// <param name="CarrierDelayMinutes">The carrier delay minutes.</param>
/// <param name="IsCarrierOutOfWindow">The is carrier out of window.</param>
/// <param name="TotalYardDwellMinutes">The total yard dwell minutes.</param>
/// <param name="WaitingBeforeDockMinutes">The waiting before dock minutes.</param>
/// <param name="ActiveOperationMinutes">The active operation minutes.</param>
/// <param name="GracePeriodMinutes">The grace period minutes.</param>
/// <param name="ExcessDwellMinutes">The excess dwell minutes.</param>
/// <param name="LiabilityClassification">The liability classification.</param>
public sealed record DwellMetrics(
    int CarrierDelayMinutes,
    bool IsCarrierOutOfWindow,
    int TotalYardDwellMinutes,
    int WaitingBeforeDockMinutes,
    int ActiveOperationMinutes,
    int GracePeriodMinutes,
    int ExcessDwellMinutes,
    string LiabilityClassification);
