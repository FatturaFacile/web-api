// <copyright file="ObservabilityRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Observability;

/// <summary>The route prefixes of the observability endpoints.</summary>
public static class ObservabilityRoutes
{
    /// <summary>The platform administration routes.</summary>
    public const string Admin = "api/v{version:apiVersion}/admin/observability";

    /// <summary>The anonymous routes.</summary>
    public const string Public = "api/v{version:apiVersion}/public";

    /// <summary>The routes every company member can read.</summary>
    public const string System = "api/v{version:apiVersion}/system";
}
