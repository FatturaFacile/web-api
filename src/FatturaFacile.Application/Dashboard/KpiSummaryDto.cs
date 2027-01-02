// <copyright file="KpiSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// The headline figures of the dashboard.
/// </summary>
/// <param name="Tenant">The company.</param>
/// <param name="Kpis">The figures.</param>
/// <param name="MetricsTimestamp">When the figures were calculated.</param>
public sealed record KpiSummaryDto(KpiSummaryTenantDto Tenant, KpiSummaryFiguresDto Kpis, DateTime MetricsTimestamp);
