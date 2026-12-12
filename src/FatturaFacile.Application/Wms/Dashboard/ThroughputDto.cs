// <copyright file="ThroughputDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The tasks completed in the period of the dashboard.
/// </summary>
/// <param name="Total">The tasks completed.</param>
/// <param name="ByType">The tasks completed per task type.</param>
/// <param name="PerDay">The tasks completed per day, oldest first.</param>
public sealed record ThroughputDto(int Total, TaskCountsDto ByType, IReadOnlyList<ThroughputDayDto> PerDay);
