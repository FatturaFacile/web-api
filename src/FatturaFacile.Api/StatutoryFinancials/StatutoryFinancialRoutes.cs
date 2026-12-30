// <copyright file="StatutoryFinancialRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.StatutoryFinancials;

/// <summary>The route and keys of the statutory financial statements.</summary>
public static class StatutoryFinancialRoutes
{
    /// <summary>The root route.</summary>
    public const string Root = "api/v{version:apiVersion}/statutory-financials";

    /// <summary>The module of the permissions.</summary>
    public const string Module = "statutory_financials";

    /// <summary>The prefix of the messages.</summary>
    public const string Messages = "statutoryFinancials.message.";
}
