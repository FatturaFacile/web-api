// <copyright file="ItalianVatModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// The module key and the route prefix of the Italian VAT endpoints (Laravel module "italian_vat", prefix "italian-vat").
/// </summary>
public static class ItalianVatModule
{
    /// <summary>The module key of the access rules.</summary>
    public const string Code = "italian_vat";

    /// <summary>The route prefix of every Italian VAT endpoint.</summary>
    public const string Route = "api/v{version:apiVersion}/italian-vat";
}
