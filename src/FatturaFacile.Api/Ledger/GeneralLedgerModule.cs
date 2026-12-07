// <copyright file="GeneralLedgerModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The module key and the route prefix of the general ledger endpoints (Laravel module "ledger", prefix "general-ledger").
/// </summary>
public static class GeneralLedgerModule
{
    /// <summary>
    /// The module key of the access rules.
    /// </summary>
    public const string Code = "ledger";

    /// <summary>
    /// The route prefix of every general ledger endpoint.
    /// </summary>
    public const string Route = "api/v{version:apiVersion}/general-ledger";

    /// <summary>
    /// The route prefix of the VAT endpoints that the ledger module serves under "vat" (the VAT period settlements).
    /// </summary>
    public const string VatRoute = "api/v{version:apiVersion}/vat";
}
