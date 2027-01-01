// <copyright file="SupplierMasterRoute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>The route and module of the supplier master endpoints.</summary>
public static class SupplierMasterRoute
{
    /// <summary>The base route.</summary>
    public const string Base = "api/v{version:apiVersion}/procurement/supplier-master";

    /// <summary>The module key.</summary>
    public const string Module = "procurement";
}
