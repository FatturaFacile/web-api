// <copyright file="KpiCockpitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A computed cockpit.</summary>
/// <param name="Dashboard">The cockpit.</param>
/// <param name="Filter">The filter applied.</param>
/// <param name="Fx">The rates.</param>
/// <param name="Widgets">The widgets.</param>
/// <param name="GeneratedAt">When it was computed (UTC).</param>
public sealed record KpiCockpitDto(KpiDashboardDto Dashboard, KpiFilterDto Filter, KpiFxDto Fx, IReadOnlyList<KpiWidgetDto> Widgets, DateTime GeneratedAt);
