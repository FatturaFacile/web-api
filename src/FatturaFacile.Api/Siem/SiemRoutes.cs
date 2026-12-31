// <copyright file="SiemRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Siem;

/// <summary>The route prefixes and the module of the SIEM.</summary>
public static class SiemRoutes
{
    /// <summary>The security console.</summary>
    public const string Security = "api/v{version:apiVersion}/security";

    /// <summary>The error reports.</summary>
    public const string Telemetry = "api/v{version:apiVersion}/telemetry";

    /// <summary>The module key.</summary>
    public const string Module = "siem";
}
