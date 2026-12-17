// <copyright file="WorkCenterShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>A weekday of the weekly calendar.</summary>
/// <param name="Weekday">The ISO weekday.</param>
/// <param name="AvailableHours">The gross hours.</param>
public sealed record WorkCenterShiftDto(int Weekday, decimal AvailableHours);
