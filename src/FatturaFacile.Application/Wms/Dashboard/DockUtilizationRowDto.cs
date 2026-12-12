// <copyright file="DockUtilizationRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// How much a dock door was booked in the period.
/// </summary>
/// <param name="DoorId">The door.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="BookedHours">The hours booked, two decimals.</param>
/// <param name="UtilizationPercent">The share of the operating hours booked, two decimals.</param>
public sealed record DockUtilizationRowDto(Guid DoorId, string Code, string? Name, string BookedHours, string UtilizationPercent);
