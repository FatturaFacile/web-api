// <copyright file="CapacityDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>The capacity and load of a day.</summary>
/// <param name="Date">The day.</param>
/// <param name="GrossHours">The calendar hours.</param>
/// <param name="AvailableHours">The hours after efficiency and availability.</param>
/// <param name="LoadHours">The planned hours still open.</param>
/// <param name="UtilizationPercent">The load over the available hours, null without capacity.</param>
/// <param name="IsException">Whether the day has a dated exception.</param>
public sealed record CapacityDayDto(DateOnly Date, decimal GrossHours, decimal AvailableHours, decimal LoadHours, decimal? UtilizationPercent, bool IsException);
