// <copyright file="SwissVatModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.SwissVat;

/// <summary>
/// The module key and the route prefix of the Swiss VAT endpoints (Laravel module "swiss_vat", prefix "swiss-vat").
/// </summary>
public static class SwissVatModule
{
    /// <summary>
    /// The module key of the access rules.
    /// </summary>
    public const string Code = "swiss_vat";

    /// <summary>
    /// The route prefix of every Swiss VAT endpoint.
    /// </summary>
    public const string Route = "api/v{version:apiVersion}/swiss-vat";
}
