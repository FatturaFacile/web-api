// <copyright file="RmaEngineModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.RmaEngine;

/// <summary>
/// The access module and the route prefix shared by the RMA engine controllers (Laravel module "rma_engine", Mod 089).
/// </summary>
public static class RmaEngineModule
{
    /// <summary>
    /// The module code checked by the module access policy.
    /// </summary>
    public const string Code = "rma_engine";

    /// <summary>
    /// The route prefix of the RMA engine endpoints.
    /// </summary>
    public const string Route = "api/v{version:apiVersion}/rma-engine";
}
