// <copyright file="CockpitBottleneckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>A work center loaded at 85 percent or more.</summary>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="WorkCenterCode">The code.</param>
/// <param name="UtilizationPercent">The utilization.</param>
public sealed record CockpitBottleneckDto(Guid WorkCenterId, string WorkCenterCode, decimal UtilizationPercent);
