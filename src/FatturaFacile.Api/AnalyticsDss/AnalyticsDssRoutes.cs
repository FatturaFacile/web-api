// <copyright file="AnalyticsDssRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.AnalyticsDss;

/// <summary>The routes and modules of the executive decision support system.</summary>
public static class AnalyticsDssRoutes
{
    /// <summary>The root route.</summary>
    public const string Root = "api/v{version:apiVersion}/analytics/dss";

    /// <summary>The read module.</summary>
    public const string Module = "bi_dss";

    /// <summary>The simulation module.</summary>
    public const string SimulateModule = "bi_dss_simulate";

    /// <summary>The export module.</summary>
    public const string ExportModule = "bi_dss_export";

    /// <summary>The administration module.</summary>
    public const string AdminModule = "bi_dss_admin";

    /// <summary>The prefix of the translated messages.</summary>
    public const string Messages = "analyticsDss.message.";
}
