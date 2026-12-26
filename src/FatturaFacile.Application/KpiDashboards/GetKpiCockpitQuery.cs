// <copyright file="GetKpiCockpitQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Computes a cockpit under the global filters.</summary>
/// <param name="Filter">The filter bar.</param>
/// <param name="Role">The role cockpit.</param>
/// <param name="DashboardId">A specific cockpit.</param>
public sealed record GetKpiCockpitQuery(KpiFilterInput Filter, string? Role, string? DashboardId) : IRequest<KpiCockpitDto>;
