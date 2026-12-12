// <copyright file="DockBaysDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The dock doors of the dashboard with their state.
/// </summary>
/// <param name="Totals">The totals.</param>
/// <param name="Doors">The doors, by code.</param>
public sealed record DockBaysDto(DockBayTotalsDto Totals, IReadOnlyList<DockBayDto> Doors);
