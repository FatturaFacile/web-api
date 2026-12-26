// <copyright file="KpiDashboardRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.KpiDashboards;

/// <summary>The routes and modules of the KPI cockpits.</summary>
public static class KpiDashboardRoutes
{
    /// <summary>The root route.</summary>
    public const string Root = "api/v{version:apiVersion}/kpi-dashboards";

    /// <summary>The module of the cockpits.</summary>
    public const string Module = "kpi_dashboards";

    /// <summary>The module of the alerts and cubes.</summary>
    public const string AdminModule = "kpi_dashboards_admin";

    /// <summary>The prefix of the message keys.</summary>
    public const string Messages = "kpi.message.";
}
