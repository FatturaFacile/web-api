// <copyright file="ProcurementModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The access module and the route prefix shared by the procurement controllers (suppliers, settings and the later slices).
/// </summary>
public static class ProcurementModule
{
    /// <summary>
    /// The module code checked by the module access policy.
    /// </summary>
    public const string Code = "procurement";

    /// <summary>
    /// The route prefix of the procurement endpoints.
    /// </summary>
    public const string Route = "api/v{version:apiVersion}/procurement";
}
