// <copyright file="GroupConsolidationRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.GroupConsolidation;

/// <summary>What the controllers of the group consolidation module share.</summary>
public static class GroupConsolidationRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/group-consolidation";

    /// <summary>The module code.</summary>
    public const string Module = "group_consolidation";

    /// <summary>The category of the suppressed CSRF rule.</summary>
    public const string CsrfCategory = "Security";

    /// <summary>The suppressed CSRF rule.</summary>
    public const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";

    /// <summary>Why the rule is suppressed.</summary>
    public const string CsrfJustification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";
}
