// <copyright file="GovernanceRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Governance;

namespace FatturaFacile.Api.Governance;

/// <summary>The routes of governance, risk and compliance.</summary>
public static class GovernanceRoutes
{
    /// <summary>The module key.</summary>
    public const string Module = GovernanceModule.Name;

    /// <summary>The root of the routes.</summary>
    public const string Root = "api/v{version:apiVersion}/governance";

    /// <summary>Reads a boolean query parameter.</summary>
    /// <param name="value">"1", "0", "true" or "false".</param>
    /// <returns>True when switched on.</returns>
    public static bool IsTrue(string? value) => string.Equals(value, "1", StringComparison.Ordinal) || (bool.TryParse(value, out var flag) && flag);
}
