// <copyright file="ResponsibilityCenterRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.ResponsibilityCenters;

/// <summary>What the controllers of the responsibility center accounting share.</summary>
public static class ResponsibilityCenterRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/responsibility-centers";

    /// <summary>The module code.</summary>
    public const string Module = "responsibility_centers";

    /// <summary>The prefix of the message keys.</summary>
    public const string Messages = "responsibilityCenters.message.";
}
