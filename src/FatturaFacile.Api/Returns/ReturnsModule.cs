// <copyright file="ReturnsModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The access module and the route prefix shared by the returns controllers (Laravel module "returns").
/// </summary>
public static class ReturnsModule
{
    /// <summary>
    /// The module code checked by the module access policy.
    /// </summary>
    public const string Code = "returns";

    /// <summary>
    /// The route prefix of the returns endpoints.
    /// </summary>
    public const string Route = "api/v{version:apiVersion}/returns";
}
