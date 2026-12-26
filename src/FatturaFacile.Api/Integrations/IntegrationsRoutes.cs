// <copyright file="IntegrationsRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Integrations;

/// <summary>Routes and module of the integrations.</summary>
public static class IntegrationsRoutes
{
    /// <summary>The module of the access rules.</summary>
    public const string Module = "integrations";

    /// <summary>The route prefix of the management endpoints.</summary>
    public const string Root = "api/v{version:apiVersion}/integrations";

    /// <summary>The route prefix of the public API.</summary>
    public const string PublicRoot = "api/v{version:apiVersion}/public";
}
