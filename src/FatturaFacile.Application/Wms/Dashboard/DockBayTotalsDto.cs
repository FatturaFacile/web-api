// <copyright file="DockBayTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The totals of the dock bays of the dashboard.
/// </summary>
/// <param name="Free">The doors that are usable and have no truck.</param>
/// <param name="Occupied">The doors with a truck checked in.</param>
/// <param name="Blocked">The doors that are not usable.</param>
/// <param name="Total">The number of doors.</param>
public sealed record DockBayTotalsDto(int Free, int Occupied, int Blocked, int Total);
