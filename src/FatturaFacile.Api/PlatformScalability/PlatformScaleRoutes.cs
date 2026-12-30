// <copyright file="PlatformScaleRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.PlatformScalability;

/// <summary>The shared values of the platform scalability routes.</summary>
public static class PlatformScaleRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/platform";

    /// <summary>The module code.</summary>
    public const string Module = "platform_scale";
}
