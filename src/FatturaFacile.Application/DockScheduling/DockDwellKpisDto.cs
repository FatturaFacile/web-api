// <copyright file="DockDwellKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The dwell time indicators.</summary>
/// <param name="TotalRecords">The total records.</param>
/// <param name="OnTimeCarrierRate">The on time carrier rate.</param>
/// <param name="AverageDwellMinutes">The average dwell minutes.</param>
/// <param name="BreachesOverGrace">The breaches over grace.</param>
/// <param name="DemurrageClaimsRejectedLateArrival">The demurrage claims rejected late arrival.</param>
/// <param name="FacilityDelayCount">The facility delay count.</param>
public sealed record DockDwellKpisDto(
    int TotalRecords, decimal OnTimeCarrierRate, decimal AverageDwellMinutes, int BreachesOverGrace, int DemurrageClaimsRejectedLateArrival, int FacilityDelayCount);
