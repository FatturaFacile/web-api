// <copyright file="KpiGridDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The grid of a cockpit.</summary>
/// <param name="Columns">The number of columns.</param>
/// <param name="RowHeight">The row height in pixels.</param>
/// <param name="Compact">The compaction of the grid.</param>
public sealed record KpiGridDto(int Columns, int RowHeight, string Compact);
