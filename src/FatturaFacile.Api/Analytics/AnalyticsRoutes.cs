// <copyright file="AnalyticsRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Analytics;

/// <summary>Route constants of the analytics endpoints.</summary>
public static class AnalyticsRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/analytics";

    /// <summary>The module that gates the endpoints.</summary>
    public const string Module = "analytics";

    /// <summary>The prefix of the message keys.</summary>
    public const string Messages = "analytics.message.";
}
