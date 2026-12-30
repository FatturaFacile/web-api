// <copyright file="ToolsRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Tools;

/// <summary>The route and permission constants of the "Tools" section.</summary>
public static class ToolsRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/tools";

    /// <summary>The permission module: every member of a company may use the tools.</summary>
    public const string Module = "tools";
}
