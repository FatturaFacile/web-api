// <copyright file="CorporateGroupRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Controllers;

namespace FatturaFacile.Api.CorporateGroup;

/// <summary>What the controllers of the corporate group share.</summary>
public static class CorporateGroupRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/corporate-group";

    /// <summary>The module code: that of the companies; the company permissions narrow it further.</summary>
    public const string Module = CompaniesController.Module;
}
