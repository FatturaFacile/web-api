// <copyright file="DockUtilizationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The utilization of the active dock doors in the period of the dashboard.
/// </summary>
/// <param name="OverallPercent">The share of the operating hours of all the doors that was booked, two decimals.</param>
/// <param name="Doors">The doors, by code.</param>
public sealed record DockUtilizationDto(string OverallPercent, IReadOnlyList<DockUtilizationRowDto> Doors);
